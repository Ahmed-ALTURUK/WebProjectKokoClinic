using Koko.Web.Models.Enums;
using Koko.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;

namespace Koko.Tests;

public class FileUploadServiceTests : IDisposable
{
    private readonly string _tempRoot;
    private readonly FileUploadService _service;

    public FileUploadServiceTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), "koko-upload-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempRoot);
        _service = new FileUploadService(new FakeWebHostEnvironment(_tempRoot));
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    [Fact]
    public async Task UploadImageAsync_ValidPng_SavesUnderUploadsAndDeletesOldUploadOnReplace()
    {
        var pngBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00 };
        var first = await _service.UploadImageAsync(CreateFormFile(pngBytes, "a.png"), "veterinerler.");
        Assert.True(first.BasariliMi);
        Assert.StartsWith("/uploads/veterinerler/", first.Deger);

        var firstDiskPath = Path.Combine(_tempRoot, first.Deger!.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        Assert.True(File.Exists(firstDiskPath));

        // Replace with a second file -> old uploaded file must be removed
        var second = await _service.UploadImageAsync(CreateFormFile(pngBytes, "b.png"), "veterinerler", oldRelativePath: first.Deger);
        Assert.True(second.BasariliMi);
        Assert.NotEqual(first.Deger, second.Deger);
        Assert.False(File.Exists(firstDiskPath));
    }

    [Fact]
    public async Task UploadImageAsync_DisallowedExtensionOrFakeBytes_FailsWithGecersizUzanti()
    {
        var exeResult = await _service.UploadImageAsync(CreateFormFile(new byte[] { 0x4D, 0x5A, 0x90 }, "bad.exe"), "blog");
        Assert.False(exeResult.BasariliMi);
        Assert.Equal(DosyaHata.GecersizUzanti, exeResult.Hata);

        // .jpg extension with non-JPEG header bytes must be rejected
        var spoofedJpg = await _service.UploadImageAsync(CreateFormFile(new byte[] { 0x01, 0x02, 0x03, 0x04 }, "fake.jpg"), "blog");
        Assert.False(spoofedJpg.BasariliMi);
        Assert.Equal(DosyaHata.GecersizUzanti, spoofedJpg.Hata);
    }

    [Fact]
    public async Task UploadImageAsync_Over2Mb_FailsWithDosyaCokBuyuk()
    {
        var tooLarge = new byte[FileUploadService.MaxFileSizeBytes + 1];
        tooLarge[0] = 0xFF;
        tooLarge[1] = 0xD8;
        tooLarge[2] = 0xFF;

        var result = await _service.UploadImageAsync(CreateFormFile(tooLarge, "huge.jpg"), "galeri");
        Assert.False(result.BasariliMi);
        Assert.Equal(DosyaHata.DosyaCokBuyuk, result.Hata);
    }

    [Fact]
    public void Delete_SeededImgAsset_DoesNotDeleteOutsideUploads()
    {
        var imgDir = Path.Combine(_tempRoot, "img");
        Directory.CreateDirectory(imgDir);
        var seededFile = Path.Combine(imgDir, "vet-1.svg");
        File.WriteAllText(seededFile, "<svg/>");

        _service.Delete("/img/vet-1.svg");

        Assert.True(File.Exists(seededFile));
    }

    private static IFormFile CreateFormFile(byte[] content, string fileName)
    {
        var stream = new MemoryStream(content);
        return new FormFile(stream, 0, content.Length, "file", fileName);
    }

    private sealed class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public FakeWebHostEnvironment(string webRootPath) => WebRootPath = webRootPath;
        public string WebRootPath { get; set; }
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ApplicationName { get; set; } = "Koko.Web";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = "Development";
    }
}
