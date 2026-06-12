using System.ComponentModel.DataAnnotations;

namespace TechStoreMVC.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Cedula { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public ICollection<Venta>? Ventas { get; set; }
}