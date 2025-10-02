using System.IO.Compression;
using System.Text;
using LicenseServer.Libs;
using LicenseServer.Repositories;
using MongoDB.Driver.GridFS;

namespace LicenseServer.Services;
public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly ILicenseRepository _licenseRepository;
    private readonly GridFSBucket _bucket;

    public ProductService(IProductRepository repository, MongoConnection mongoConnection, ILicenseRepository licenseRepository)
    {
        _repository = repository;
        _licenseRepository = licenseRepository;
        _bucket = new GridFSBucket(mongoConnection.Database);
    }

    public async Task<string> UploadProductFileAsync(string productId, IFormFile file)
    {
        return await _repository.UploadProductFileAsync(productId, file);
    }

    public async Task<dynamic> DownloadProductFileAsync(string productId, string licenseKey, string userId)
    {

        var license = await _licenseRepository.GetLicenseByKeyAsync(licenseKey);
        if (license == null || license.ProductId != productId || license.UserId != userId || !license.IsActive)
            throw new UnauthorizedAccessException("Unauthorized access.");

        var fileId = await _repository.GetProductFileIdAsync(productId);
        if (fileId == null)
            throw new FileNotFoundException("Product file not found.");

        using var ms = new MemoryStream();
        var fileName = fileId.fileName;
        await _bucket.DownloadToStreamAsync(fileId.fileId, ms);
        var originalFileBytes = ms.ToArray();

        using var outputStream = new MemoryStream();

        using (var jarArchive = new ZipArchive(outputStream, ZipArchiveMode.Create, true))
        using (var originalJarStream = new MemoryStream(originalFileBytes))
        using (var originalArchive = new ZipArchive(originalJarStream, ZipArchiveMode.Read))
        {
            foreach (var entry in originalArchive.Entries)
            {
                var newEntry = jarArchive.CreateEntry(entry.FullName);

                using var entryInputStream = entry.Open();
                using var entryOutputStream = newEntry.Open();
                await entryInputStream.CopyToAsync(entryOutputStream);
            }

            var licenseEntry = jarArchive.CreateEntry("license.yml");
            using var licenseStream = new StreamWriter(licenseEntry.Open(), Encoding.UTF8);
            await licenseStream.WriteAsync($"licenseKey: {licenseKey}");
        }
        return new
        {
            bytes = outputStream.ToArray(),
            fileName
        };
    }

}