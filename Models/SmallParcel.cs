using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementAPI.Models
{
    public class SmallParcel : Order, IDeliverable
    {
        [NotMapped]
        public Order? DecoratedOrder { get; set; }
        public SmallParcel(int userId, string deliveryAddress, bool isDelivered, Order order) : base(userId, deliveryAddress, isDelivered)
        {
            this.DecoratedOrder = order;
            BaseDeliveryCost = CalculateDeliveryCost();
        }

        public SmallParcel(int userId, string deliveryAddress, Order order) : base(userId, deliveryAddress)
        {
            this.DecoratedOrder = order;
            BaseDeliveryCost = CalculateDeliveryCost();
        }

        public double CalculateDeliveryCost()
        {
            //small parcels increase delivery cost by 4
            return DecoratedOrder.CalculateDeliveryCost() + 4;
        }


    }
}
