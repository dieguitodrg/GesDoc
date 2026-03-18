using GesDoc.Data;
using GesDoc.Services.Storage;
using Microsoft.EntityFrameworkCore;

namespace GesDoc.Services;

public class DocumentoService
{
    private readonly ApplicationDbContext _context;
    private readonly IStorageProvider _storageProvider;
    
    public DocumentoService(ApplicationDbContext context, StorageProviderFactory storageFactory)
    {
        _context = context;
        _storageProvider = storageFactory.GetProvider();
    }
    
    public async Task<List<Documento>> GetAllAsync()
    {
        return await _context.Documentos
            .OrderByDescending(d => d.FechaSubida)
            .ToListAsync();
    }
    
    public async Task<Documento?> GetByIdAsync(int id)
    {
        return await _context.Documentos.FindAsync(id);
    }
    
    public async Task<Documento> UploadAsync(Stream fileStream, string fileName, string? descripcion, 
        string? categoria, string? etiquetas, string? uploadedBy, bool esPublico = false)
    {
        var container = "documentos";
        var path = await _storageProvider.SaveAsync(fileStream, fileName, container);
        
        var documento = new Documento
        {
            Nombre = Path.GetFileNameWithoutExtension(fileName),
            Descripcion = descripcion,
            NombreOriginal = fileName,
            TipoContenido = GetContentType(fileName),
            Tamano = fileStream.Length,
            RutaArchivo = path,
            Categoria = categoria,
            Etiquetas = etiquetas,
            SubidoPor = uploadedBy,
            EsPublico = esPublico,
            FechaSubida = DateTime.UtcNow
        };
        
        _context.Documentos.Add(documento);
        await _context.SaveChangesAsync();
        
        return documento;
    }
    
    public async Task<Stream> GetFileStreamAsync(string path)
    {
        return await _storageProvider.GetAsync(path);
    }
    
    public async Task DeleteAsync(int id)
    {
        var documento = await _context.Documentos.FindAsync(id);
        if (documento != null)
        {
            await _storageProvider.DeleteAsync(documento.RutaArchivo);
            _context.Documentos.Remove(documento);
            await _context.SaveChangesAsync();
        }
    }
    
    public async Task<int> GetCountAsync()
    {
        return await _context.Documentos.CountAsync();
    }
    
    private static string GetContentType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".ppt" => "application/vnd.ms-powerpoint",
            ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            ".txt" => "text/plain",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".zip" => "application/zip",
            _ => "application/octet-stream"
        };
    }
}
