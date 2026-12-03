using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementAPI.Models
{
    public class LargeParcel : Order, IDeliverable
    {
        [NotMapped]
        public Order? DecoratedOrder { get; set; }
        public LargeParcel(int userId, string deliveryAddress, bool isDelivered, Order order) : base(userId, deliveryAddress, isDelivered)
        {
            this.DecoratedOrder = order;
            BaseDeliveryCost = CalculateDeliveryCost();
        }

        public LargeParcel(int userId, string deliveryAddress, Order order) : base(userId, deliveryAddress)
        {
            this.DecoratedOrder = order;
            BaseDeliveryCost = CalculateDeliveryCost();
        }

        public double CalculateDeliveryCost()
        {
            //large parcels increase delivery cost by 6
            return this.DecoratedOrder.CalculateDeliveryCost() + 6;
        }


    }
}
