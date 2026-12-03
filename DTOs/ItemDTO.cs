namespace OrderManagementAPI.DTOs
{
    public class ItemDTO
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = "Unknown";
        public double ItemPrice { get; set; }
        public int Quantity { get; set; } 

    }
}
