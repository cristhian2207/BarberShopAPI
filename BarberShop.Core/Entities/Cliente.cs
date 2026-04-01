
namespace BarberShop.Core.Entities;

public class Cliente : AuditEntity
{
    public int Id { get; set; }
    public virtual List<Cita> HistorialDeCitas { get; set; } = [];
    public int BarberoAsignadoId { get; set; }
    public virtual Barbero BarberoAsignado { get; set; } = new();
    public string UserId { get; set; } = string.Empty;
    public virtual Usuario User { get; set; } = new();
    public int CantidadDeCitas => HistorialDeCitas.Count;
    public int CitasSinPagar { get; set; } = 0;
}
