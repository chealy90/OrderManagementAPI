using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementAPI;
using OrderManagementAPI.Models;
using OrderManagementAPI.DTOs;
using System.Diagnostics;
using System.Security.Claims;


[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;
    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Order
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDTO>>> GetOrder()
    {
        var role = User.FindFirst("Role")?.Value;
        if (role != "StoreAssistant" && role != "DeliveryDriver")
        {
            return StatusCode(403, "Only store assistants and delivery drivers can access all orders.");
        }

        IDeliverableFactory deliverableFactory = new IDeliverableFactory();
        var orders = await _context.Orders.ToListAsync();
        Debug.WriteLine("Pre Factory: "  + orders[0].OrderId);
        var deliverables = orders.Select(order => deliverableFactory.CreateDeliverable(order));
        var deliverableDTOs = deliverables.Select(deliverable => new OrderDTO
        {
            OrderId = deliverable.DecoratedOrder.OrderId,
            UserId = deliverable.userId,
            DeliveryAddress = deliverable.DeliveryAddress,
            IsDelivered = deliverable.IsDelivered,
            TotalDeliveryCost = deliverable.CalculateDeliveryCost()
        }).ToList();

        return Ok(deliverableDTOs);
    }

    // GET: api/Order/5
    [Authorize]
    [HttpGet("{orderid}")]
    public async Task<ActionResult<OrderDTO>> GetOrder(int orderid)
    {
        var order = await _context.Orders.FindAsync(orderid);



        if (order == null)
        {
            return NotFound();
        }


        var role = User.FindFirst("Role")?.Value;
        if (role != "StoreAssistant" && role != "DeliveryDriver" && order.userId != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value))
        {
            return StatusCode(403, "Only staff or the owner can view orders");
        }

        var orderDTO = new OrderDTO
        {
            OrderId = order.OrderId,
            UserId = order.userId,
            DeliveryAddress = order.DeliveryAddress,
            IsDelivered = order.IsDelivered,
            TotalDeliveryCost = order.CalculateDeliveryCost()
        };

        return Ok(orderDTO);
    }


    // GET: api/Orders/User/5
    [Authorize]
    [HttpGet("User/{userid}")]
    public async Task<ActionResult<IEnumerable<OrderDTO>>> GetOrderByUserId(int userid)
    {
        var role = User.FindFirst("Role")?.Value;
        if (role != "StoreAssistant" && role != "DeliveryDriver" && userid != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value))
        {
            return StatusCode(403, "Only staff or the owner can view orders");
        }

        IDeliverableFactory deliverableFactory = new IDeliverableFactory();
        var orders = await _context.Orders.Where(o => o.userId == userid).ToListAsync();
        var deliverables = orders.Select(order => deliverableFactory.CreateDeliverable(order));
        var deliverableDTOs = deliverables.Select(deliverable => new OrderDTO
        {
            OrderId = deliverable?.DecoratedOrder?.OrderId ?? 0,
            UserId = deliverable.userId,
            DeliveryAddress = deliverable.DeliveryAddress,
            IsDelivered = deliverable.IsDelivered,
            TotalDeliveryCost = deliverable.CalculateDeliveryCost()
        }).ToList();

        return deliverableDTOs;
    }


    

    // PUT: api/Orders/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [Authorize]
    [HttpPut("{orderid}")]
    public async Task<IActionResult> PutOrder(int? orderid, OrderPutReqDTO orderDTO)
    {
        if (orderid != orderDTO.OrderId)
        {
            return BadRequest();
        }

        var role = User.FindFirst("Role")?.Value;
        if ((role != "StoreAssistant" && role != "DeliveryDriver"))
        {
            return StatusCode(403, "Only staff can edit orders");
        }

        var order = await _context.Orders.FindAsync(orderid);
        order.DeliveryAddress = orderDTO.DeliveryAddress;
        order.IsDelivered = orderDTO.IsDelivered;


        try
        {
            await _context.SaveChangesAsync();
            OrderDTO updatedOrderDTO = new OrderDTO
            {
                OrderId = order.OrderId,
                UserId = order.userId,
                DeliveryAddress = order.DeliveryAddress,
                IsDelivered = order.IsDelivered,
                TotalDeliveryCost = order.CalculateDeliveryCost()
            };

            return Ok(updatedOrderDTO);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!OrderExists(orderid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        return NoContent();
    }

    // POST: api/Order
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<OrderDTO>> PostOrder(Order order)
    {
        var userid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        Debug.WriteLine("From Order: " + order.userId);
        Debug.WriteLine("From User:" + userid);

        if (userid != order.userId.ToString())
        {
            return StatusCode(403, "You can only create orders for yourself.");
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        OrderDTO returnDTO = new OrderDTO
        {
            OrderId = order.OrderId,
            UserId = order.userId,
            DeliveryAddress = order.DeliveryAddress,
            IsDelivered = order.IsDelivered,
            TotalDeliveryCost = order.CalculateDeliveryCost()
        };

        return StatusCode(201, returnDTO);
    }

    // DELETE: api/Order/5
    [Authorize]
    [HttpDelete("{orderid}")]
    public async Task<IActionResult> DeleteOrder(int? orderid)
    {
        var role = User.FindFirst("Role")?.Value;
        if (role != "StoreAssistant")
        {
            return StatusCode(403, "Only store assistants can delete orders");
        }

        var order = await _context.Orders.FindAsync(orderid);
        if (order == null)
        {
            return NotFound();
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool OrderExists(int? orderid)
    {
        return _context.Orders.Any(e => e.OrderId == orderid);
    }
}
