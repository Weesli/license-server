using LicenseServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace LicenseServer.Controllers
{

    public class GenerateLicenseRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public int MaxIpAddresses { get; set; }
    }

    [ApiController]
    public class LicenseController : ControllerBase
    {

        private readonly ILicenseService _licenseService;

        public LicenseController(ILicenseService licenseService)
        {
            _licenseService = licenseService;
        }

        [HttpGet("api/public/license/status")]
        public IActionResult GetStatus()
        {
            return Ok("License Server is running.");
        }

        [HttpGet("api/private/license/{discordId}")]
        public IActionResult GetLicenses([FromRoute] string discordId)
        {
            var licenses = _licenseService.GetLicensesByDiscordId(discordId);
            return Ok(licenses);
        }

        [HttpPost("api/private/license/generate")]
        public async Task<IActionResult> GenerateLicense([FromBody] GenerateLicenseRequest request)
        {
            var licenseKey = await _licenseService.GenerateLicenseAsync(
                request.UserId,
                request.ProductId,
                request.MaxIpAddresses
            );

            return Ok(new { LicenseKey = licenseKey });
        }


        [HttpGet("api/public/license/validate/{key}")]
        public IActionResult ValidateLicense([FromRoute] string key)
        {
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var result = _licenseService.ValidateLicenseAsync(key, ipAddress).Result;
            return result;
        }
    }
}