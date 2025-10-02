using LicenseServer.Models;

namespace LicenseServer.Repositories;

public interface ILicenseRepository
{
    Task<License> CreateLicenseAsync(License license);
    Task<License?> GetLicenseByKeyAsync(string key);
    Task<License> UpdateLicenseAsync(License license);
    Task<bool> DeleteLicenseAsync(string key);
    IEnumerable<License> GetLicensesByDiscordId(string discordId);
}