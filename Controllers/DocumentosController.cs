using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GesDoc.Data;
using GesDoc.Services;
using Microsoft.EntityFrameworkCore;

namespace GesDoc.Controllers;

[Authorize]
public class DocumentosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly DocumentoService _documentoService;

    public DocumentosController(ApplicationDbContext context, DocumentoService documentoService)
    {
        _context = context;
        _documentoService = documentoService;
    }

    public async Task<IActionResult> Index()
    {
        var documentos = await _context.Documentos
            .OrderByDescending(d => d.FechaSubida)
            .ToListAsync();
        return View(documentos);
    }

    public IActionResult Subir()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Subir(IFormFile archivo, string? descripcion, string? categoria, string? etiquetas, bool esPublico = false)
    {
        if (archivo == null || archivo.Length == 0)
        {
            ModelState.AddModelError("", "Por favor selecciona un archivo");
            return View();
        }

        try
        {
            using var memoryStream = new MemoryStream();
            await archivo.CopyToAsync(memoryStream);
            memoryStream.Position = 0;
            
            var userName = User.Identity?.Name ?? "Anonymous";
            
            await _documentoService.UploadAsync(
                memoryStream,
                archivo.FileName,
                descripcion,
                categoria,
                etiquetas,
                userName,
                esPublico
            );

            TempData["Mensaje"] = "Archivo subido correctamente";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error al subir: {ex.Message}");
            return View();
        }
    }

    public async Task<IActionResult> Descargar(int id)
    {
        var documento = await _context.Documentos.FindAsync(id);
        if (documento == null)
        {
            return NotFound();
        }

        try
        {
            var stream = await _documentoService.GetFileStreamAsync(documento.RutaArchivo);
            return File(stream, documento.TipoContenido, documento.NombreOriginal);
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var documento = await _context.Documentos.FindAsync(id);
        if (documento == null)
        {
            return NotFound();
        }

        await _documentoService.DeleteAsync(id);
        TempData["Mensaje"] = "Documento eliminado";
        
        return RedirectToAction(nameof(Index));
    }
}
