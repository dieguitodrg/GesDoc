using Microsoft.Extensions.Configuration;

namespace GesDoc.Services.Storage;

public class FileSystemStorageProvider : IStorageProvider
{
    private readonly string _basePath;
    
    public FileSystemStorageProvider(IConfiguration configuration)
    {
        _basePath = configuration["Storage:FileSystem:Path"] 
            ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        
        if (!Directory.Exists(_basePath))
        {
            Directory.CreateDirectory(_basePath);
        }
    }

    public string ProviderName => "FileSystem";

    public async Task<string> SaveAsync(Stream fileStream, string fileName, string container)
    {
        var containerPath = Path.Combine(_basePath, container);
        Console.WriteLine(containerPath);
        if (!Directory.Exists(containerPath))
        {
            Directory.CreateDirectory(containerPath);
        }

        var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
        Console.WriteLine(uniqueFileName);
        var filePath = Path.Combine(containerPath, uniqueFileName);
        
        Console.WriteLine(filePath);

        using var stream = new FileStream(filePath, FileMode.Create);
        await fileStream.CopyToAsync(stream);
        
        return Path.Combine(container, uniqueFileName);
    }

    public async Task<Stream> GetAsync(string path)
    {
        var fullPath = Path.Combine(_basePath, path);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException("File not found", fullPath);
        }
        
        return File.OpenRead(fullPath);
    }

    public Task DeleteAsync(string path)
    {
        var fullPath = Path.Combine(_basePath, path);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
        return Task.CompletedTask;
    }
}
