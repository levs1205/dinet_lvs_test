namespace Dinet.Orders.Application.Orders.DTOs
{
    public class UpdateOrderDto
    {
        public string Customer { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public List<UpdateOrderDetailDto> Details { get; set; } = new();
    }

    public class UpdateOrderDetailDto
    {
        public int? Id { get; set; } // null para nuevos detalles
        public string Product { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}