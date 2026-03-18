using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;

namespace GesDoc.Services.Storage;

public class AzureBlobStorageProvider : IStorageProvider
{
    private readonly BlobServiceClient _blobServiceClient;
    
    public AzureBlobStorageProvider(IConfiguration configuration)
    {
        var connectionString = configuration["Storage:Azure:ConnectionString"] 
            ?? throw new InvalidOperationException("Azure storage connection string not configured");
        _blobServiceClient = new BlobServiceClient(connectionString);
    }

    public string ProviderName => "AzureBlob";

    public async Task<string> SaveAsync(Stream fileStream, string fileName, string container)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(container);
        await containerClient.CreateIfNotExistsAsync();
        
        var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
        var blobClient = containerClient.GetBlobClient(uniqueFileName);
        
        await blobClient.UploadAsync(fileStream, overwrite: true);
        
        return $"{container}/{uniqueFileName}";
    }

    public async Task<Stream> GetAsync(string path)
    {
        var parts = path.Split('/', 2);
        var containerName = parts[0];
        var blobName = parts.Length > 1 ? parts[1] : path;
        
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);
        
        var response = await blobClient.DownloadAsync();
        return response.Value.Content;
    }

    public async Task DeleteAsync(string path)
    {
        var parts = path.Split('/', 2);
        var containerName = parts[0];
        var blobName = parts.Length > 1 ? parts[1] : path;
        
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);
        
        await blobClient.DeleteIfExistsAsync();
    }
}
