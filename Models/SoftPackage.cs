using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementAPI.Models
{
    public class SoftPackage: Order, IDeliverable
    {
        [NotMapped]
        public Order? DecoratedOrder { get; set; }
        public SoftPackage(int userId, string deliveryAddress, bool isDelivered, Order order) : base(userId, deliveryAddress, isDelivered)
        {
            this.DecoratedOrder = order;
            BaseDeliveryCost = CalculateDeliveryCost();
        }

        public SoftPackage(int userId, string deliveryAddress, Order order) : base(userId, deliveryAddress)
        {
            this.DecoratedOrder = order;
            BaseDeliveryCost = CalculateDeliveryCost();
        }

        public double CalculateDeliveryCost()
        {
            //soft packages increase delivery cost by 2
            return DecoratedOrder.CalculateDeliveryCost() + 2;
        }


    }
}
