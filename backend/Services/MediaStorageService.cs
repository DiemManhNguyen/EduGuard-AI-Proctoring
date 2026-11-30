using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace ProctoringApp.API.Services
{
    public interface IMediaStorageService
    {
        bool IsCloudEnabled { get; }
        Task<string> SaveBytesAsync(string folder, string fileName, byte[] bytes, string contentType, CancellationToken ct = default);
        Task<bool> DeleteByUrlAsync(string? mediaUrl, CancellationToken ct = default);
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

        public bool IsCloudEnabled => _s3Client != null && !string.IsNullOrWhiteSpace(_bucketName);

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

        public async Task<bool> DeleteByUrlAsync(string? mediaUrl, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(mediaUrl))
                return false;

            var trimmed = mediaUrl.Trim();

            if (IsCloudEnabled && _s3Client != null && !string.IsNullOrWhiteSpace(_bucketName))
            {
                var objectKey = ExtractS3ObjectKey(trimmed);
                if (!string.IsNullOrWhiteSpace(objectKey))
                {
                    try
                    {
                        await _s3Client.DeleteObjectAsync(new DeleteObjectRequest
                        {
                            BucketName = _bucketName,
                            Key = objectKey
                        }, ct);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Xóa Cloud Storage thất bại cho key {ObjectKey}.", objectKey);
                        return false;
                    }
                }
            }

            if (trimmed.StartsWith('/'))
            {
                var relativePath = trimmed.Split('?', '#')[0].TrimStart('/');
                if (string.IsNullOrWhiteSpace(relativePath))
                    return false;

                var wwwrootPath = Path.GetFullPath(Path.Combine(_env.ContentRootPath, "wwwroot"));
                var parts = relativePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
                var localPath = Path.GetFullPath(Path.Combine(new[] { wwwrootPath }.Concat(parts).ToArray()));

                if (!localPath.StartsWith(wwwrootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    return false;

                if (File.Exists(localPath))
                {
                    File.Delete(localPath);
                    return true;
                }
            }

            return false;
        }

        private string? ExtractS3ObjectKey(string url)
        {
            string? key = null;

            if (!string.IsNullOrWhiteSpace(_publicBaseUrl))
            {
                var publicPrefix = _publicBaseUrl.TrimEnd('/') + "/";
                if (url.StartsWith(publicPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    key = url.Substring(publicPrefix.Length);
                }
            }

            if (key == null && !string.IsNullOrWhiteSpace(_endpoint))
            {
                var endpointBucketPrefix = $"{_endpoint.TrimEnd('/')}/{_bucketName}/";
                var endpointPrefix = $"{_endpoint.TrimEnd('/')}/";
                if (url.StartsWith(endpointBucketPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    key = url.Substring(endpointBucketPrefix.Length);
                }
                else if (url.StartsWith(endpointPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    key = url.Substring(endpointPrefix.Length);
                }
            }

            if (key == null && !string.IsNullOrWhiteSpace(_bucketName))
            {
                var s3Prefix = $"https://{_bucketName}.s3.amazonaws.com/";
                if (url.StartsWith(s3Prefix, StringComparison.OrdinalIgnoreCase))
                {
                    key = url.Substring(s3Prefix.Length);
                }
            }

            return key?.Split('?', '#')[0].TrimStart('/');
        }

        private static string? FirstNonEmpty(params string?[] values)
            => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))?.Trim();
    }
}
