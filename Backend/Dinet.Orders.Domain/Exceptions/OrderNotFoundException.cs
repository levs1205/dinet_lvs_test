using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dinet.Orders.Domain.Exceptions
{
    public class OrderNotFoundException : DomainException
    {
        public OrderNotFoundException(int orderId)
            : base($"Orden con ID {orderId} no fue encontrada")
        {
        }
    }
}
