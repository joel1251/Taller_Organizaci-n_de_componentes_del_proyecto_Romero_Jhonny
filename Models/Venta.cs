using System.ComponentModel.DataAnnotations.Schema;

namespace TechStoreMVC.Models;

public class Venta
{
    public int Id { get; set; }

    public DateTime FechaVenta { get; set; } = DateTime.Now;

    public decimal Total { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public int ClienteId { get; set; }

    [ForeignKey("ClienteId")]
    public Cliente? Cliente { get; set; }

    public ICollection<DetalleVenta>? Detalles { get; set; }
}