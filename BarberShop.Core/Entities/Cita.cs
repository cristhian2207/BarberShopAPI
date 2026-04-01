using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberShop.Core.Entities
{
    public class Cita : AuditEntity
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public int CorteSeleccionadoId { get; set; }
        public virtual Corte CorteSeleccionado { get; set; } = new();
        public int BarberoAsignadoId { get; set; }
        public virtual Barbero BarberoAsignado { get; set; } = new();
        public int ClienteAsignadoId { get; set; }
        public virtual Cliente ClienteAsignado { get; set; } = new();
        public decimal PrecioTotal { get; set; }
        public bool Pagado { get; set; }
    }
}
