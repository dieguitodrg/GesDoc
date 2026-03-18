namespace GesDoc.Services.Storage;

public interface IStorageProvider
{
    Task<string> SaveAsync(Stream fileStream, string fileName, string container);
    Task<Stream> GetAsync(string path);
    Task DeleteAsync(string path);
    string ProviderName { get; }
}
