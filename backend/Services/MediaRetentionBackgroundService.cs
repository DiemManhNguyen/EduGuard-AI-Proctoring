using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;

namespace ProctoringApp.API.Services
{
    public readonly record struct MediaCleanupResult(
        int DeletedFilesCount,
        int ClearedSessionsCount,
        int ClearedLogsCount);

    public class MediaRetentionBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<MediaRetentionBackgroundService> _logger;

        public MediaRetentionBackgroundService(
            IServiceScopeFactory scopeFactory,
            IConfiguration config,
            ILogger<MediaRetentionBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _config = config;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var retentionDays = _config.GetValue<int>("Storage:RetentionDays", 0);
            if (retentionDays <= 0)
            {
                _logger.LogInformation("MediaRetentionBackgroundService bị tắt vì Storage:RetentionDays <= 0.");
                return;
            }

            // Chờ ứng dụng khởi động ổn định trước khi chạy lần đầu
            try
            {
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }

            await RunCleanupIterationAsync(retentionDays, stoppingToken);

            using var timer = new PeriodicTimer(TimeSpan.FromHours(24));
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (!await timer.WaitForNextTickAsync(stoppingToken))
                        break;

                    await RunCleanupIterationAsync(retentionDays, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }
        }

        private async Task RunCleanupIterationAsync(int retentionDays, CancellationToken ct)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var storage = scope.ServiceProvider.GetRequiredService<IMediaStorageService>();

                var result = await CleanupExpiredMediaAsync(db, storage, retentionDays, ct);
                if (result.DeletedFilesCount > 0 || result.ClearedSessionsCount > 0 || result.ClearedLogsCount > 0)
                {
                    _logger.LogInformation(
                        "Dọn dẹp media tự động (>{RetentionDays} ngày): đã xóa {DeletedFiles} tệp, làm sạch {Sessions} phiên thi và {Logs} nhật ký.",
                        retentionDays,
                        result.DeletedFilesCount,
                        result.ClearedSessionsCount,
                        result.ClearedLogsCount);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi chạy MediaRetentionBackgroundService.");
            }
        }

        /// <summary>
        /// Xóa tệp media (ảnh check-in, ảnh vi phạm, âm thanh vi phạm) của các kỳ thi đã kết thúc
        /// quá <paramref name="olderThanDays"/> ngày, giữ nguyên điểm số phiên thi và bản ghi nhật ký vi phạm.
        /// </summary>
        public static async Task<MediaCleanupResult> CleanupExpiredMediaAsync(
            ApplicationDbContext db,
            IMediaStorageService storage,
            int olderThanDays,
            CancellationToken ct = default)
        {
            var cutoff = DateTime.UtcNow.AddDays(-olderThanDays);

            var oldExamIds = await db.Exams
                .AsNoTracking()
                .Where(e => e.EndTime < cutoff)
                .Select(e => e.Id)
                .ToListAsync(ct);

            if (oldExamIds.Count == 0)
            {
                return new MediaCleanupResult(0, 0, 0);
            }

            var oldSessionIds = await db.ExamSessions
                .AsNoTracking()
                .Where(s => oldExamIds.Contains(s.ExamId))
                .Select(s => s.Id)
                .ToListAsync(ct);

            var sessionsWithMedia = await db.ExamSessions
                .Where(s => oldExamIds.Contains(s.ExamId) &&
                            s.CheckinSnapshotUrl != null &&
                            s.CheckinSnapshotUrl != "")
                .ToListAsync(ct);

            var logsWithMedia = oldSessionIds.Count == 0
                ? new List<Models.CheatingLog>()
                : await db.CheatingLogs
                    .Where(l => oldSessionIds.Contains(l.ExamSessionId) &&
                                ((l.SnapshotUrl != null && l.SnapshotUrl != "") ||
                                 (l.AudioUrl != null && l.AudioUrl != "")))
                    .ToListAsync(ct);

            int deletedFilesCount = 0;

            foreach (var session in sessionsWithMedia)
            {
                if (await storage.DeleteByUrlAsync(session.CheckinSnapshotUrl, ct))
                {
                    deletedFilesCount++;
                }
                session.CheckinSnapshotUrl = null;
            }

            foreach (var log in logsWithMedia)
            {
                if (!string.IsNullOrEmpty(log.SnapshotUrl))
                {
                    if (await storage.DeleteByUrlAsync(log.SnapshotUrl, ct))
                    {
                        deletedFilesCount++;
                    }
                    log.SnapshotUrl = null;
                }

                if (!string.IsNullOrEmpty(log.AudioUrl))
                {
                    if (await storage.DeleteByUrlAsync(log.AudioUrl, ct))
                    {
                        deletedFilesCount++;
                    }
                    log.AudioUrl = null;
                }
            }

            if (sessionsWithMedia.Count > 0 || logsWithMedia.Count > 0)
            {
                await db.SaveChangesAsync(ct);
            }

            return new MediaCleanupResult(deletedFilesCount, sessionsWithMedia.Count, logsWithMedia.Count);
        }
    }
}
