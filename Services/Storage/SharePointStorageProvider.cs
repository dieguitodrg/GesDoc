using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using Azure.Identity;

namespace GesDoc.Services.Storage;

public class SharePointStorageProvider : IStorageProvider
{
    private readonly GraphServiceClient _graphClient;
    private readonly string _driveId;
    
    public SharePointStorageProvider(IConfiguration configuration)
    {
        var tenantId = configuration["Storage:SharePoint:TenantId"];
        var clientId = configuration["Storage:SharePoint:ClientId"];
        var clientSecret = configuration["SharePoint:ClientSecret"];
        
        if (string.IsNullOrEmpty(tenantId) || string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
        {
            throw new InvalidOperationException("SharePoint configuration not complete");
        }

        var clientSecretCredential = new ClientSecretCredential(tenantId, clientId, clientSecret);
        _graphClient = new GraphServiceClient(clientSecretCredential);
        _driveId = configuration["Storage:SharePoint:DriveId"] ?? throw new InvalidOperationException("SharePoint DriveId not configured");
    }

    public string ProviderName => "SharePoint";

    public async Task<string> SaveAsync(Stream fileStream, string fileName, string container)
    {
        using var memoryStream = new MemoryStream();
        await fileStream.CopyToAsync(memoryStream);
        memoryStream.Position = 0;

        var path = $"{container}/{Guid.NewGuid()}_{fileName}";
        
        await _graphClient.Drives[_driveId].Root.ItemWithPath(path).Content.PutAsync(memoryStream);
        
        return path;
    }

    public async Task<Stream> GetAsync(string path)
    {
        var stream = await _graphClient.Drives[_driveId].Root.ItemWithPath(path).Content.GetAsync();
        return stream;
    }

    public async Task DeleteAsync(string path)
    {
        await _graphClient.Drives[_driveId].Root.ItemWithPath(path).DeleteAsync();
    }
}
