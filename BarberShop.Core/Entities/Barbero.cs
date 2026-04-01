namespace BarberShop.Core.Entities;

public class Barbero : AuditEntity
{
    public int Id { get; set; }
    public virtual List<Cita> Citas { get; set; } = [];
    public virtual List<Cliente> Clientes { get; set; } = [];
    public string UserId { get; set; } = string.Empty;
    public virtual Usuario User { get; set; } = new();
    public bool IsAvailable { get; set; } = true;
}
