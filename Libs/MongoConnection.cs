using LicenseServer.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LicenseServer.Libs;

public class MongoConnection
{
    private readonly IMongoDatabase _database;
    public MongoConnection(IOptions<MongoDbSettings> settings)
    {
        var MongoDBSettings = settings.Value;
        var client = new MongoClient(MongoDBSettings.ConnectionString);
        _database = client.GetDatabase(MongoDBSettings.Database);
    }

    public IMongoCollection<T> GetCollection<T>(string name)
    {
        return _database.GetCollection<T>(name);
    }

    public IMongoDatabase Database => _database;
}