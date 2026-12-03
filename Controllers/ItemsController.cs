using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementAPI.DTOs;
using OrderManagementAPI.Models;

[Route("api/[controller]")]
[ApiController]
public class ItemsController : ControllerBase
{
    private readonly AppDbContext _context;
    public ItemsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Item
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItemDTO>>> GetItem()
    {
        var allItems = await _context.Items.ToListAsync();
        var allItemsDTOs = allItems.Select(item => new ItemDTO
        {
            ItemId = item.ItemId,
            ItemName = item.ItemName,
            ItemPrice = item.ItemPrice,
            Quantity = item.Quantity
        }).ToList();

        return allItemsDTOs;
    }

    // GET: api/Item/5
    [HttpGet("{itemid}")]
    public async Task<ActionResult<ItemDTO>> GetItem(int itemid)
    {
        var item = await _context.Items.FindAsync(itemid);

        if (item == null)
        {
            return NotFound();
        }

        var itemDTO = new ItemDTO
        {
            ItemId = item.ItemId,
            ItemName = item.ItemName,
            ItemPrice = item.ItemPrice,
            Quantity = item.Quantity
        };

        return itemDTO;
    }

    // PUT: api/Item/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [Authorize]
    [HttpPut("{itemid}")]
    public async Task<ActionResult<ItemDTO>> PutItem(int? itemid, ItemPutReqDTO itemDTO)
    {
        if (itemid != itemDTO.ItemId)
        {
            return BadRequest();
        }


        var role = User.FindFirst("Role")?.Value;
        if (role != "StoreAssistant")
        {
            return StatusCode(403, "Only store assistants can edit items");
        }

        var item = await _context.Items.FindAsync(itemid);
        item.ItemName = itemDTO.ItemName;
        item.ItemPrice = itemDTO.ItemPrice;
        item.Quantity = itemDTO.Quantity;



        //_context.Entry(item).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            var itemNewDTO = new ItemDTO
            {
                ItemId = item.ItemId,
                ItemName = item.ItemName,
                ItemPrice = item.ItemPrice,
                Quantity = item.Quantity
            };
            return itemNewDTO;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ItemExists(itemid))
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

    // POST: api/Item
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ItemDTO>> PostItem(Item item)
    {
        var role = User.FindFirst("Role")?.Value;
        if (role != "StoreAssistant")
        {
            return StatusCode(403, "Only Store Assistants may create items.");
        }


        _context.Items.Add(item);
        await _context.SaveChangesAsync();
        var itemid = item.ItemId;

        var itemNewDTO = new ItemDTO
        {
            ItemId = item.ItemId,
            ItemName = item.ItemName,
            ItemPrice = item.ItemPrice,
            Quantity = item.Quantity
        };
        


        return CreatedAtAction("GetItem", new { itemid = item.ItemId }, itemNewDTO);
    }

    // DELETE: api/Item/5
    [Authorize]
    [HttpDelete("{itemid}")]
    public async Task<IActionResult> DeleteItem(int? itemid)
    {
        var role = User.FindFirst("Role")?.Value;
        if (role != "StoreAssistant")
        {
            return StatusCode(403, "Only Store Assistants may delete items.");
        }

        var item = await _context.Items.FindAsync(itemid);
        if (item == null)
        {
            return NotFound();
        }

        _context.Items.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ItemExists(int? itemid)
    {
        return _context.Items.Any(e => e.ItemId == itemid);
    }
}
