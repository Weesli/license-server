using LicenseServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace LicenseServer.Controllers;

[ApiController]
public class ProductController
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }
    [HttpGet("api/public/product/{productId}/{licenseKey}/download/{userId}")]
    public async Task<IActionResult> DownloadProductAsZip(string productId, string licenseKey, string userId)
    {
        try
        {
            var data = await _productService.DownloadProductFileAsync(productId, licenseKey, userId);
            return new FileContentResult(data.bytes, "application/zip")
            {
                FileDownloadName = $"{data.fileName}"
            };
        }
        catch (FileNotFoundException ex)
        {
            return new NotFoundObjectResult(new { message = ex.Message });
        }
    }

    [HttpPost("api/private/product/{productId}/upload")]
    public async Task<IActionResult> UploadProductFile([FromRoute] string productId, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return new BadRequestObjectResult(new { message = "No file uploaded." });

        var fileId = await _productService.UploadProductFileAsync(productId, file);
        return new OkObjectResult(new { FileId = fileId });
    }
}