using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementAPI.Models
{
    public class Order : IDeliverable
    {
        public int OrderId { get; set; }
        public string DeliveryAddress { get; set; }
        public bool IsDelivered { get; set; }
        public double BaseDeliveryCost { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem >();
        public ICollection<Item> Items { get; set; } = new List<Item>();

        [NotMapped]
        public Order? DecoratedOrder { get; set; }

        public User? user { get; set; } = null;
        public int userId { get; set; }

        public Order() { }

        public Order(int userid, string deliveryAddress, bool isDelivered)
        {
            userId = userid;
            DeliveryAddress = deliveryAddress;
            IsDelivered = isDelivered;
            BaseDeliveryCost = CalculateDeliveryCost();

        }

        public Order(int userid, string deliveryAddress)
        {
            userId = userid;
            this.DeliveryAddress = deliveryAddress;
            this.IsDelivered = false;
            BaseDeliveryCost = CalculateDeliveryCost();
        }

        public double CalculateDeliveryCost()
        {
            //minimum is 5, decorators add extra depending on package 
            if (this.BaseDeliveryCost == 0)
            {
                return 5;

            }
            else
            {
                return this.BaseDeliveryCost;
            }
        }
    }
}
