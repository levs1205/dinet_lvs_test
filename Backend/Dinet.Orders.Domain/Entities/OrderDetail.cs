using Dinet.Orders.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dinet.Orders.Domain.Entities
{
    public class OrderDetail: BaseEntity
    {
        public int OrderId { get; private set; }
        public string Product { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal Subtotal { get; private set; }

        // Navigation property
        public Order Order { get; private set; } = null!;

        private OrderDetail() { } // For EF Core

        public OrderDetail(string product, int quantity, decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(product))
                throw new ArgumentException("El producto no puede estar vacío", nameof(product));

            if (quantity <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

            if (unitPrice < 0)
                throw new ArgumentException("El precio unitario no puede ser negativo", nameof(unitPrice));

            Product = product;
            Quantity = quantity;
            UnitPrice = unitPrice;
            CalculateSubtotal();
        }

        public void UpdateQuantityAndPrice(int quantity, decimal unitPrice)
        {
            if (quantity <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

            if (unitPrice < 0)
                throw new ArgumentException("El precio unitario no puede ser negativo", nameof(unitPrice));

            Quantity = quantity;
            UnitPrice = unitPrice;
            CalculateSubtotal();
            UpdateTimestamp();
        }

        private void CalculateSubtotal()
        {
            Subtotal = Quantity * UnitPrice;
        }
    }
}
