using Koko.Web.Models;
using Koko.Web.Models.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Koko.Web.Services;

// Saves uploaded images under wwwroot/uploads/{folder} with strict extension, magic-byte, and 2 MB size checks.
public class FileUploadService : IFileUploadService
{
    public const long MaxFileSizeBytes = 2 * 1024 * 1024; // 2 MB

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private readonly IWebHostEnvironment _env;

    public FileUploadService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<Result<string>> UploadImageAsync(IFormFile? file, string folder, string? oldRelativePath = null)
    {
        if (file == null || file.Length == 0)
        {
            return Result<string>.Basarisiz(DosyaHata.BosDosya);
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return Result<string>.Basarisiz(DosyaHata.DosyaCokBuyuk);
        }

        // Prevent path traversal in folder name (allow letters, digits, dash, underscore only).
        if (string.IsNullOrWhiteSpace(folder) || !folder.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_'))
        {
            return Result<string>.Basarisiz(DosyaHata.GecersizKlasor);
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
        {
            return Result<string>.Basarisiz(DosyaHata.GecersizUzanti);
        }

        // Verify the file header (magic bytes) matches the claimed image type.
        if (!await HasValidImageSignatureAsync(file, extension))
        {
            return Result<string>.Basarisiz(DosyaHata.GecersizUzanti);
        }

        var normalizedExt = extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
            ? ".jpg"
            : extension.ToLowerInvariant();

        var webRoot = _env.WebRootPath;
        var targetDir = Path.Combine(webRoot, "uploads", folder);
        Directory.CreateDirectory(targetDir);

        var fileName = $"{Guid.NewGuid():N}{normalizedExt}";
        var fullPath = Path.Combine(targetDir, fileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Delete the previous uploaded file only after the new one is safely saved.
        Delete(oldRelativePath);

        return Result<string>.Basari($"/uploads/{folder}/{fileName}");
    }

    public void Delete(string? relativePath)
    {
        // Only delete files under /uploads/ so seeded /img/*.svg assets are never removed.
        if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var uploadsRoot = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads"));
        var candidate = Path.GetFullPath(Path.Combine(_env.WebRootPath, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));

        if (!candidate.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (File.Exists(candidate))
        {
            File.Delete(candidate);
        }
    }

    private static async Task<bool> HasValidImageSignatureAsync(IFormFile file, string extension)
    {
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length));

        if (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            // JPEG starts with FF D8 FF
            return bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        }

        if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
        {
            // PNG starts with 89 50 4E 47 0D 0A 1A 0A
            return bytesRead >= 8 &&
                   header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                   header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;
        }

        if (extension.Equals(".webp", StringComparison.OrdinalIgnoreCase))
        {
            // WEBP starts with "RIFF" + 4 bytes + "WEBP"
            return bytesRead >= 12 &&
                   header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F' &&
                   header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P';
        }

        return false;
    }
}
