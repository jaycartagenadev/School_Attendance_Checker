namespace SchoolAttendance.Infrastructure.Settings;

public sealed class MinioSettings
{
    public const string SectionName = "MinIO";
    public string Endpoint { get; init; } = default!;
    public string AccessKey { get; init; } = default!;
    public string SecretKey { get; init; } = default!;
    public bool UseSSL { get; init; } = false;
    public string ProfilePhotosBucket { get; init; } = "profile-photos";
}
