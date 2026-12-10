namespace GiveAid.Services;

public interface IFileUploadService
{
    Task<string> SaveImageAsync(IFormFile file, string subFolder);
    void DeleteImage(string? relativePath);
}

public class FileUploadService : IFileUploadService
{
    public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private static readonly string[] AllowedContentTypes =
        ["image/jpeg", "image/png", "image/webp", "image/gif"];

    private readonly IWebHostEnvironment _environment;

    public FileUploadService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveImageAsync(IFormFile file, string subFolder)
    {
        if (file is null || file.Length == 0)
            throw new InvalidOperationException("No file was uploaded.");

        if (file.Length > MaxFileSizeBytes)
            throw new InvalidOperationException("The image must be smaller than 5 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new InvalidOperationException("Only JPG, PNG, WEBP or GIF images are allowed.");

        if (!AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
            throw new InvalidOperationException("The uploaded file is not a recognised image type.");

        var safeFolder = new string(subFolder.Where(char.IsLetterOrDigit).ToArray());
        if (string.IsNullOrWhiteSpace(safeFolder)) safeFolder = "gallery";

        var uploadRoot = Path.Combine(_environment.WebRootPath, "uploads", safeFolder);
        Directory.CreateDirectory(uploadRoot);

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(uploadRoot, fileName);

        await using (var stream = new FileStream(fullPath, FileMode.CreateNew))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/{safeFolder}/{fileName}";
    }

    public void DeleteImage(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return;
        if (!relativePath.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase)) return;

        var candidate = Path.GetFullPath(
            Path.Combine(_environment.WebRootPath, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));

        var uploadsRoot = Path.GetFullPath(Path.Combine(_environment.WebRootPath, "uploads"));
        if (!candidate.StartsWith(uploadsRoot, StringComparison.OrdinalIgnoreCase)) return;

        if (File.Exists(candidate))
        {
            try { File.Delete(candidate); }
            catch (IOException) { /* file is in use, skip it */ }
        }
    }
}
