namespace Dinet.Orders.Application.Orders.DTOs
{
    public class CreateOrderDto
    {
        public string Customer { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public List<CreateOrderDetailDto> Details { get; set; } = new();
    }

    public class CreateOrderDetailDto
    {
        public string Product { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}