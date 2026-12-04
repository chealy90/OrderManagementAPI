using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementAPI.DTOs;
using OrderManagementAPI.Models;
using System.Security.Claims;


[Route("api/[controller]")]
[ApiController]
public class OrderItemsController : Controller
{
    private readonly AppDbContext _context;
    public OrderItemsController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpGet("{orderid}")]
    public async Task<ActionResult<IEnumerable<OrderItemsDTO>>> GetOrderItemsByOrderId(int orderid)
    {
        var userid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var order = await _context.Orders.FindAsync(orderid);

        if (order.userId != int.Parse(userid)) {
            return StatusCode(403, "You cannot edit another user's order.");
        }

        var orderItems = await _context.OrderItems.Where(orderItem => orderItem.OrderId == orderid).ToListAsync();
        var orderItemsDTOs = orderItems.Select(oi => new OrderItemsDTO
        {
            ItemId = oi.ItemId,
            Quantity = oi.Quantity
        });

        return StatusCode(200, orderItemsDTOs);
    }

    [Authorize]
    [HttpPut("{orderid}")]
    public async Task<ActionResult<IEnumerable<OrderItemsDTO>>> UpdateOrderItemsByOrderId(int orderid, IEnumerable<OrderItemsDTO> orderItems)
    {
        var userid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var order = await _context.Orders.FindAsync(orderid);

        if (order.userId != int.Parse(userid))
        {
            return StatusCode(403, "You cannot edit another user's order.");
        }

        foreach (OrderItemsDTO oiDTO in orderItems)
        {
            OrderItem oi = await _context.OrderItems.Where(oi => oi.OrderId == orderid && oi.ItemId == oiDTO.ItemId).FirstOrDefaultAsync();
            //create if not exist
            if (oi == null && oiDTO.Quantity != 0)
            {
                await _context.OrderItems.AddAsync(new OrderItem
                {
                    OrderId = orderid,
                    ItemId = oiDTO.ItemId,
                    Quantity = oiDTO.Quantity
                });
            }
            else if (oi != null && oiDTO.Quantity == 0)
            {
                _context.Remove(oi);
            }
            else
            {
                oi.Quantity = oiDTO.Quantity;
            }
        }
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
