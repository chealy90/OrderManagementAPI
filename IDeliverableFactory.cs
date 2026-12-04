using OrderManagementAPI.Models;
using System.Diagnostics;
namespace OrderManagementAPI
{
    public class IDeliverableFactory
    {
        public IDeliverable CreateDeliverable(Order order) {
            int numItems = 0;
            Debug.WriteLine($"OrderID: {order.OrderId}");
            foreach (var item in order.OrderItems)
            {
                numItems += item.Quantity;
            }

            if (numItems == 0)
            {
                throw new ArgumentException("Order must contain at least one item.");
            }

            if (numItems <= 5)
            {
                return new SoftPackage(order.userId, order.DeliveryAddress, order.IsDelivered, order);
            }
            else if (numItems <= 10)
            {
                return new SmallParcel(order.userId, order.DeliveryAddress, order.IsDelivered, order);
            }
            else
            {
                return new LargeParcel(order.OrderId, order.DeliveryAddress, order.IsDelivered, order);
            }

        }
    }
}
