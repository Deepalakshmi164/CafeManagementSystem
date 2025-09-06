namespace CafeManagementSystem.Models
{
    public class Order
    {

        public int OrderId { get; set; }
        public int DrinkId { get; set; }
        public string CustomerName { get; set; }
        public int Quantity { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
