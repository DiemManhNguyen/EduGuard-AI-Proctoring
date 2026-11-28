using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace ProctoringApp.API.Services
{
    public interface IMediaStorageService
    {
        Task<string> SaveBytesAsync(string folder, string fileName, byte[] bytes, string contentType, CancellationToken ct = default);
    }

    /// <summary>
    /// Lưu tệp bằng chứng (ảnh vi phạm, ảnh check-in, âm thanh, avatar, ảnh câu hỏi)
    /// lên Cloud Object Storage chuẩn S3 (Cloudflare R2 / AWS S3 / MinIO) khi được cấu hình,
    /// hoặc tự động lưu cục bộ trong wwwroot khi chạy phát triển local.
    /// </summary>
    public class MediaStorageService : IMediaStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<MediaStorageService> _logger;
        private readonly string? _bucketName;
        private readonly string? _publicBaseUrl;
        private readonly string? _endpoint;
        private readonly IAmazonS3? _s3Client;

        public MediaStorageService(IConfiguration config, IWebHostEnvironment env, ILogger<MediaStorageService> logger)
        {
            _env = env;
            _logger = logger;

            _endpoint = FirstNonEmpty(config["Storage:Endpoint"], config["STORAGE_ENDPOINT"]);
            var accessKey = FirstNonEmpty(config["Storage:AccessKey"], config["STORAGE_ACCESS_KEY"]);
            var secretKey = FirstNonEmpty(config["Storage:SecretKey"], config["STORAGE_SECRET_KEY"]);
            _bucketName = FirstNonEmpty(config["Storage:BucketName"], config["STORAGE_BUCKET_NAME"]);
            _publicBaseUrl = FirstNonEmpty(config["Storage:PublicBaseUrl"], config["STORAGE_PUBLIC_BASE_URL"])?.TrimEnd('/');
            var region = FirstNonEmpty(config["Storage:Region"], config["STORAGE_REGION"]) ?? "auto";

            if (!string.IsNullOrWhiteSpace(_bucketName) &&
                !string.IsNullOrWhiteSpace(accessKey) &&
                !string.IsNullOrWhiteSpace(secretKey))
            {
                var s3Config = new AmazonS3Config
                {
                    ForcePathStyle = true
                };

                if (!string.IsNullOrWhiteSpace(_endpoint))
                {
                    s3Config.ServiceURL = _endpoint.TrimEnd('/');
                    if (!string.IsNullOrWhiteSpace(region) && !string.Equals(region, "auto", StringComparison.OrdinalIgnoreCase))
                    {
                        s3Config.AuthenticationRegion = region;
                    }
                }
                else
                {
                    s3Config.RegionEndpoint = RegionEndpoint.GetBySystemName(region);
                }

                var credentials = new BasicAWSCredentials(accessKey, secretKey);
                _s3Client = new AmazonS3Client(credentials, s3Config);
            }
        }

        public async Task<string> SaveBytesAsync(string folder, string fileName, byte[] bytes, string contentType, CancellationToken ct = default)
        {
            var cleanFolder = folder.Trim('/').Replace('\\', '/');

            if (_s3Client != null && !string.IsNullOrWhiteSpace(_bucketName))
            {
                var objectKey = $"{cleanFolder}/{fileName}";
                try
                {
                    await using var stream = new MemoryStream(bytes);
                    var request = new PutObjectRequest
                    {
                        BucketName = _bucketName,
                        Key = objectKey,
                        InputStream = stream,
                        ContentType = contentType,
                        DisablePayloadSigning = true
                    };

                    await _s3Client.PutObjectAsync(request, ct);

                    if (!string.IsNullOrWhiteSpace(_publicBaseUrl))
                    {
                        return $"{_publicBaseUrl}/{objectKey}";
                    }

                    if (!string.IsNullOrWhiteSpace(_endpoint))
                    {
                        return $"{_endpoint.TrimEnd('/')}/{_bucketName}/{objectKey}";
                    }

                    return $"https://{_bucketName}.s3.amazonaws.com/{objectKey}";
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Upload Cloud Storage thất bại cho key {ObjectKey}, fallback về lưu cục bộ.", objectKey);
                }
            }

            // Fallback: lưu cục bộ trong wwwroot/<folder>/<fileName>
            var folderParts = cleanFolder.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var localFolder = Path.Combine(new[] { _env.ContentRootPath, "wwwroot" }.Concat(folderParts).ToArray());
            if (!Directory.Exists(localFolder)) Directory.CreateDirectory(localFolder);

            var localPath = Path.Combine(localFolder, fileName);
            await File.WriteAllBytesAsync(localPath, bytes, ct);

            return $"/{cleanFolder}/{fileName}";
        }

        private static string? FirstNonEmpty(params string?[] values)
            => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))?.Trim();
    }
}
