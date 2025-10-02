namespace Dinet.Orders.Application.Orders.DTOs
{
    public class OrderDetailDto
    {
        public int Id { get; set; }
        public string Product { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
    }
}