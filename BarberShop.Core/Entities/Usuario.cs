using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarberShop.Core.Entities
{
    public class Usuario : IdentityUser
    {
        public string Cedula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        [NotMapped]
        public string NombreCompleto => $"{Nombre} {Apellido}";
        public string Edad { get; set; } = string.Empty;
        public byte[] FotoDelUsuario { get; set; } = [];
    }
}
