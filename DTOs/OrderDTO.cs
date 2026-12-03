namespace OrderManagementAPI.DTOs
{
    public class OrderDTO
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public string DeliveryAddress { get; set; } = "Unknown";
        public bool IsDelivered { get; set; }
        public double TotalDeliveryCost { get; set; }
    }
}
