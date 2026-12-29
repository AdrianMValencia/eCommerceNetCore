using eCommerce.Api.Enums;

namespace eCommerce.Api.Entities
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderState OrderState { get; set; }
        public User? User { get; set; }
        public List<OrderDetail>? OrderDetails { get; set; }
        public decimal Total { get; set; }
    }

    public class OrderDetail
    {
        public int OrderDetailId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public int ProductId { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
    }
}
