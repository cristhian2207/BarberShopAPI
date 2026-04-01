using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberShop.Core.Entities
{
    public class AuditEntity
    {
        public DateTime CreationDate { get; set; }
        public DateTime ModificationDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }

        public void SetCreationDate() => CreationDate = DateTime.Now;
        public void SetModificationDate() => ModificationDate = DateTime.Now;
    }
}
