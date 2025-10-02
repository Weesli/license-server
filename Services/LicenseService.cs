
using LicenseServer.Models;
using LicenseServer.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LicenseServer.Services;

public class LicenseService : ILicenseService
{

    private readonly ILicenseRepository _licenseRepository;

    public LicenseService(ILicenseRepository licenseRepository)
    {
        _licenseRepository = licenseRepository;
    }

    public async Task<string> GenerateLicenseAsync(string userId, string productId, int maxIpAddresses)
    {
        var licenseKey = "";
        // format is XXXX-XXXX-XXXX-XXXX 
        var segments = 4;
        var segmentLength = 4;
        var random = new Random();
        for (int i = 0; i < segments; i++)
        {
            if (i > 0)
            {
                licenseKey += "-";
            }
            for (int j = 0; j < segmentLength; j++)
            { // A-Z or 0-9
                if (random.Next(2) == 0)
                {
                    licenseKey += (char)random.Next('0', '9' + 1);
                }
                else
                {
                    licenseKey += (char)random.Next('A', 'Z' + 1);
                }
            }
        }
        await _licenseRepository.CreateLicenseAsync(new Models.License
        {
            Key = licenseKey,
            UserId = userId,
            ProductId = productId,
            MaxIpAddresses = maxIpAddresses,
            IpAddresses = new List<string>(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });
        return licenseKey;
    }

        public IEnumerable<License> GetLicensesByDiscordId(string discordId)
        {
            return _licenseRepository.GetLicensesByDiscordId(discordId) ?? Enumerable.Empty<License>();
        }

    public async Task<bool> RevokeLicenseAsync(string licenseKey)
    {
        await _licenseRepository.DeleteLicenseAsync(licenseKey);
        return true;
    }

    public async Task<IActionResult> ValidateLicenseAsync(string licenseKey, string ipAddress)
    {
        var segments = licenseKey.Split('-');
        if (segments.Length != 4 || segments.Any(s => s.Length != 4 || !s.All(c => char.IsLetterOrDigit(c))))
        {
            return new BadRequestObjectResult(new { message = "Invalid license key format." });
        }
        var license = await _licenseRepository.GetLicenseByKeyAsync(licenseKey);
        if (license == null)
        {
            return new NotFoundObjectResult(new { message = "License not found." });
        }
        if (!license.IsActive)
        {
            return new BadRequestObjectResult(new { message = "License is not active." });
        }
        if (!license.IpAddresses.Contains(ipAddress))
        {
            if (license.IpAddresses.Count >= license.MaxIpAddresses)
            {
                return new BadRequestObjectResult(new { message = "Maximum number of IP addresses reached." });
            }
            license.IpAddresses.Add(ipAddress);
            await _licenseRepository.UpdateLicenseAsync(license);
        }
        return new OkObjectResult(new { message = "License is valid." });
    }
}