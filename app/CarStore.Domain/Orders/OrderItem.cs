using CarStore.Domain.Cars;

namespace CarStore.Domain.Orders
{
    public class OrderItem : Entity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }
        
        public int CarId { get; set; }
        public Car Car { get; set; }
        
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}
