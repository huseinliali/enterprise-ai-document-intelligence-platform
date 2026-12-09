namespace DocuMind.Application.Services;

public interface IFileStorageService
{
    Task<FileUploadResult> UploadAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken = default);
}
public sealed record FileUploadResult(
    string StorageKey,
    string FileName,
    long FileSize,
    string ContentType);