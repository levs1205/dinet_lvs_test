using Dinet.Orders.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dinet.Orders.Domain.Events
{
    public class OrderUpdateEvent : IDomainEvent
    {
        public int OrderId { get; }
        public string Customer { get; }
        public decimal NewTotal { get; }
        public DateTime OccurredOn { get; }

        public OrderUpdateEvent(int orderId, string customer, decimal newTotal)
        {
            OrderId = orderId;
            Customer = customer;
            NewTotal = newTotal;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
