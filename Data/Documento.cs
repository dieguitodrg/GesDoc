using System.ComponentModel.DataAnnotations;

namespace GesDoc.Data;

public class Documento
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string Nombre { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Descripcion { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string NombreOriginal { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string TipoContenido { get; set; } = string.Empty;
    
    public long Tamano { get; set; }
    
    [Required]
    public string RutaArchivo { get; set; } = string.Empty;
    
    public DateTime FechaSubida { get; set; } = DateTime.UtcNow;
    
    [MaxLength(100)]
    public string? Categoria { get; set; }
    
    [MaxLength(50)]
    public string? Etiquetas { get; set; }
    
    public string? SubidoPor { get; set; }
    
    public bool EsPublico { get; set; } = false;
}
