namespace OrderManagementAPI.DTOs
{
    public class OrderPutReqDTO
    {
        public int OrderId { get; set; }
        public string DeliveryAddress { get; set; } = "Unknown";
        public bool IsDelivered { get; set; }

    }
}
