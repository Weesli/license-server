using MongoDB.Bson;

namespace LicenseServer.Repositories;

public interface IProductRepository
{
    Task<string> UploadProductFileAsync(string productId, IFormFile file);
    Task<dynamic?> GetProductFileIdAsync(string productId);
}