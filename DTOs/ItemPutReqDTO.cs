namespace OrderManagementAPI.DTOs
{
    public class ItemPutReqDTO
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = "Unknown";
        public double ItemPrice { get; set; } = 0.0;
        public int Quantity { get; set; }
    }
}
