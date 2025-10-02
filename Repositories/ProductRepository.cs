using LicenseServer.Libs;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;

namespace LicenseServer.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly MongoConnection _mongoConnection;
    private readonly GridFSBucket _gridFSBucket;
    private readonly IMongoCollection<BsonDocument> _products;

    public ProductRepository(MongoConnection mongoConnection)
    {
        _mongoConnection = mongoConnection;
        _gridFSBucket = new GridFSBucket(_mongoConnection.Database);
        _products = _mongoConnection.Database.GetCollection<BsonDocument>("products");
    }

    public async Task<string> UploadProductFileAsync(string productId, IFormFile file)
    {
        using var stream = file.OpenReadStream();

        var fileId = await _gridFSBucket.UploadFromStreamAsync(file.FileName, stream);

        var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(productId));
        var update = Builders<BsonDocument>.Update.Set("FileId", new
        {
            fileId,
            fileName = file.FileName,
        });

        await _products.UpdateOneAsync(filter, update);

        return fileId.ToString();
    }

    public async Task<dynamic?> GetProductFileIdAsync(string productId)
    {
        var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(productId));
        var product = await _products.Find(filter).FirstOrDefaultAsync();

        if (product == null || !product.Contains("FileId"))
            return null;

        var fileIdDoc = product["FileId"].AsBsonDocument;
        return new
        {
            fileId = fileIdDoc["fileId"].AsObjectId,
            fileName = fileIdDoc["fileName"].AsString
        };
    }
}
