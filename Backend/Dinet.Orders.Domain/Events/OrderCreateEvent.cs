using Dinet.Orders.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dinet.Orders.Domain.Events
{
    public class OrderCreateEvent : IDomainEvent
    {
        public int OrderId { get; }
        public string Customer { get; }
        public decimal Total { get; }
        public DateTime OccurredOn { get; }

        public OrderCreateEvent(int orderId, string customer, decimal total)
        {
            OrderId = orderId;
            Customer = customer;
            Total = total;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
