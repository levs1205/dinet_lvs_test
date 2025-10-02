using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dinet.Orders.Domain.Common
{
    public class BaseEntity
    {
        public int Id { get; protected set; }
        public DateTime CreatedAt { get; protected set; }
        public DateTime? UpdatedAt { get; protected set; }

        protected BaseEntity()
        {
            CreatedAt = DateTime.Now; // Cambiar de UtcNow a Now para usar horario local
        }

        public void UpdateTimestamp()
        {
            UpdatedAt = DateTime.Now; // Cambiar de UtcNow a Now para usar horario local
        }
    }
}
