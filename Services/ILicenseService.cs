using LicenseServer.Models;
using Microsoft.AspNetCore.Mvc;

namespace LicenseServer.Services;

public interface ILicenseService
{
    Task<string> GenerateLicenseAsync(string userId, string productId, int maxIpAddresses);
    Task<IActionResult> ValidateLicenseAsync(string licenseKey, string ipAddress);
    Task<bool> RevokeLicenseAsync(string licenseKey);
    IEnumerable<License> GetLicensesByDiscordId(string discordId);
}