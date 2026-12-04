using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementAPI.Models
{
    public class OrderItem
    {
        public int OrderId { get; set; }


        [NotMapped]
        public Order Order { get; set; } = null!;

        public int ItemId { get; set; }

        [NotMapped]
        public Item Item { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
