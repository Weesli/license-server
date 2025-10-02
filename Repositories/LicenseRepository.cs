using LicenseServer.Libs;
using LicenseServer.Models;
using MongoDB.Driver;

namespace LicenseServer.Repositories;

public class LicenseRepository : ILicenseRepository
{

    private readonly IMongoCollection<License> _licenses;

    public LicenseRepository(MongoConnection mongoConnection)
    {
        _licenses = mongoConnection.GetCollection<License>("licenses");
    }

    public async Task<License> CreateLicenseAsync(License license)
    {
        await _licenses.InsertOneAsync(license);
        return license;
    }

    public async Task<bool> DeleteLicenseAsync(string key)
    {
        await _licenses.DeleteOneAsync(l => l.Key == key);
        return true;
    }

    public async Task<License?> GetLicenseByKeyAsync(string key)
    {
        await Task.CompletedTask;
        return await _licenses.Find(l => l.Key == key).FirstOrDefaultAsync();
    }

    public async Task<License> UpdateLicenseAsync(License license)
    {
        await _licenses.ReplaceOneAsync(l => l.Id == license.Id, license);
        return license;
    }

    public IEnumerable<License> GetLicensesByDiscordId(string discordId)
    {
        var licenses = _licenses.Find(l => l.UserId == discordId).ToList();
        return licenses;
    }
}