using System;

namespace WindowsServiceOrders
{
    /// <summary>
    /// Clase que simula una orden de compra
    /// </summary>
    public class Order
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsProcessed { get; set; }
        public DateTime? ProcessedDate { get; set; }

        public Order(int id, string productName, int quantity, decimal price)
        {
            Id = id;
            ProductName = productName;
            Quantity = quantity;
            Price = price;
            CreatedDate = DateTime.Now;
            IsProcessed = false;
            ProcessedDate = null;
        }

        public void MarkAsProcessed()
        {
            IsProcessed = true;
            ProcessedDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"Orden #{Id}: {ProductName} (Cant: {Quantity}, Precio: ${Price:F2}) - {(IsProcessed ? "PROCESADA" : "PENDIENTE")}";
        }
    }
}