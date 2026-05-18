using System.Text;
using Microsoft.AspNetCore.Http;
using GLMS.Web.Services;
using Xunit;

namespace GLMS.Tests.Tests;

// Verifies file-upload validation in ContractService.SavePdfAsync.
public class PdfUploadTests
{
    [Fact]
    public async Task SavePdfAsync_ValidPdf_SavesAndReturnsRelativePath()
    {
        // Arrange — temp directory to isolate this test from the wwwroot.
        var temp = Path.Combine(Path.GetTempPath(), "glms-tests-" + Guid.NewGuid());
        Directory.CreateDirectory(temp);
        var file = MakeFormFile("report.pdf", "%PDF-1.4 sample", "application/pdf");

        try
        {
            // Act
            var path = await ContractService.SavePdfAsync(file, temp);

            // Assert — relative URL points at the uploads folder and the file exists on disk.
            Assert.StartsWith("/uploads/", path);
            Assert.EndsWith(".pdf", path);

            var diskPath = Path.Combine(temp, "uploads", Path.GetFileName(path));
            Assert.True(File.Exists(diskPath));
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }

    [Fact]
    public async Task SavePdfAsync_ExeFile_ThrowsInvalidOperationException()
    {
        var file = MakeFormFile("payload.exe", "MZ", "application/x-msdownload");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            ContractService.SavePdfAsync(file, Path.GetTempPath()));
    }

    [Fact]
    public async Task SavePdfAsync_NullFile_ThrowsInvalidOperationException()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            ContractService.SavePdfAsync(null!, Path.GetTempPath()));
    }

    [Fact]
    public async Task SavePdfAsync_UppercaseExtension_AcceptsPdf()
    {
        var temp = Path.Combine(Path.GetTempPath(), "glms-tests-" + Guid.NewGuid());
        Directory.CreateDirectory(temp);
        var file = MakeFormFile("Agreement.PDF", "%PDF", "application/pdf");

        try
        {
            var path = await ContractService.SavePdfAsync(file, temp);
            Assert.EndsWith(".pdf", path);
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }

    // Helper that builds an IFormFile from an in-memory string — keeps tests independent of disk fixtures.
    private static IFormFile MakeFormFile(string fileName, string contents, string contentType)
    {
        var bytes = Encoding.UTF8.GetBytes(contents);
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "signedAgreement", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };
    }
}
