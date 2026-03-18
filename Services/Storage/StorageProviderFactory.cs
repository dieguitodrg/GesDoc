using Microsoft.Extensions.Configuration;

namespace GesDoc.Services.Storage;

public class StorageProviderFactory
{
    private readonly IStorageProvider _provider;
    
    public StorageProviderFactory(IConfiguration configuration)
    {
        var providerType = configuration["Storage:Provider"] ?? "FileSystem";
        
        _provider = providerType switch
        {
            "AzureBlob" => new AzureBlobStorageProvider(configuration),
            "SharePoint" => new SharePointStorageProvider(configuration),
            _ => new FileSystemStorageProvider(configuration)
        };
    }
    
    public IStorageProvider GetProvider() => _provider;
}
