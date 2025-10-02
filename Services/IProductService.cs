namespace LicenseServer.Services;
public interface IProductService
{
    Task<string> UploadProductFileAsync(string productId, IFormFile file);
    Task<dynamic> DownloadProductFileAsync(string productId, string licenseKey, string userId);
}