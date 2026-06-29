namespace SchoolAttendance.Domain.Services;

/// <summary>Abstraction for object storage operations (MinIO).</summary>
public interface IStorageService
{
    Task<string> UploadAsync(Stream stream, string fileName, string contentType, string bucketName, CancellationToken cancellationToken = default);
    Task<Stream> DownloadAsync(string objectName, string bucketName, CancellationToken cancellationToken = default);
    Task DeleteAsync(string objectName, string bucketName, CancellationToken cancellationToken = default);
    Task<string> GetPresignedUrlAsync(string objectName, string bucketName, int expirySeconds = 3600, CancellationToken cancellationToken = default);
}
