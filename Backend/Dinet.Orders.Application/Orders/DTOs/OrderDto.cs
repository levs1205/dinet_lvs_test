namespace Dinet.Orders.Application.Orders.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Customer { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public List<OrderDetailDto> Details { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}