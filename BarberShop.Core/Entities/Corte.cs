namespace BarberShop.Core.Entities
{
    public class Corte : AuditEntity
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public byte[] Foto { get; set; } = [];
        public decimal Precio { get; set; }
    }
}
