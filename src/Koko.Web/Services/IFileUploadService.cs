using Koko.Web.Models;
using Microsoft.AspNetCore.Http;

namespace Koko.Web.Services;

public interface IFileUploadService
{
    Task<Result<string>> UploadImageAsync(IFormFile? file, string folder, string? oldRelativePath = null);
    void Delete(string? relativePath);
}
