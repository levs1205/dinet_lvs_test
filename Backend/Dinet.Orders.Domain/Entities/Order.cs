using Dinet.Orders.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dinet.Orders.Domain.Entities
{
    public class Order: BaseEntity
    {
        public DateTime Date { get; private set; }
        public string Customer { get; private set; } = string.Empty;
        public decimal Total { get; private set; }

        private readonly List<OrderDetail> _details = new();
        public IReadOnlyCollection<OrderDetail> Details => _details.AsReadOnly();

        private Order() { } // For EF Core

        public Order(string customer, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(customer))
                throw new ArgumentException("El cliente no puede estar vacío", nameof(customer));

            Customer = customer;
            Date = date;
            Total = 0;
        }

        public void AddDetail(string product, int quantity, decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(product))
                throw new ArgumentException("El producto no puede estar vacío", nameof(product));

            if (quantity <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

            if (unitPrice < 0)
                throw new ArgumentException("El precio unitario no puede ser negativo", nameof(unitPrice));

            var detail = new OrderDetail(product, quantity, unitPrice);
            _details.Add(detail);
            RecalculateTotal();
        }

        public void UpdateDetail(int detailId, int quantity, decimal unitPrice)
        {
            var detail = _details.FirstOrDefault(d => d.Id == detailId);
            if (detail == null)
                throw new ArgumentException("Detalle no encontrado", nameof(detailId));

            detail.UpdateQuantityAndPrice(quantity, unitPrice);
            RecalculateTotal();
        }

        public void RemoveDetail(int detailId)
        {
            var detail = _details.FirstOrDefault(d => d.Id == detailId);
            if (detail != null)
            {
                _details.Remove(detail);
                RecalculateTotal();
            }
        }

        public void ValidateSingleOrderPerClientPerDay(IEnumerable<Order> existingOrders)
        {
            var orderOnSameDate = existingOrders
                .Any(o => o.Customer.Equals(Customer, StringComparison.OrdinalIgnoreCase)
                         && o.Date.Date == Date.Date
                         && o.Id != Id);

            if (orderOnSameDate)
                throw new InvalidOperationException($"Ya existe una orden para el cliente {Customer} en la fecha {Date:yyyy-MM-dd}");
        }

        private void RecalculateTotal()
        {
            Total = _details.Sum(d => d.Subtotal);
            UpdateTimestamp();
        }

        public void ValidateOrderHasDetails()
        {
            if (!_details.Any())
                throw new InvalidOperationException("Una orden debe tener al menos un detalle");
        }

        public void UpdateCustomer(string newCustomer)
        {
            if (string.IsNullOrWhiteSpace(newCustomer))
                throw new ArgumentException("El cliente no puede estar vacío", nameof(newCustomer));

            Customer = newCustomer;
            UpdateTimestamp();
        }

        public void UpdateDate(DateTime newDate)
        {
            Date = newDate;
            UpdateTimestamp();
        }

        public void UpdateCustomerAndDate(string newCustomer, DateTime newDate)
        {
            UpdateCustomer(newCustomer);
            UpdateDate(newDate);
        }
    }
}
