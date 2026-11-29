using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementAPI.Models;
using Microsoft.AspNetCore.Identity;
using OrderManagementAPI.DTOs;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;



[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/User
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDTO>>> GetUser()
    {
        List<User> users = await _context.Users.ToListAsync();
        List<UserDTO> userDTOs = users.Select(user => new UserDTO
        {
            UserId = user.UserId,
            Username = user.Username,
            Role = user.Role,
            Address = user.Address,
            Department = user.Department,
            LicencePlate = user.LicencePlate
        }).ToList();

        return userDTOs;
    }

    // GET: api/User/5
    [HttpGet("{userid}")]
    public async Task<ActionResult<UserDTO>> GetUser(int userid)
    {
        var user = await _context.Users.FindAsync(userid);

        if (user == null)
        {
            return NotFound();
        }

        var userDTO = new UserDTO
        {
            UserId = user.UserId,
            Username = user.Username,
            Role = user.Role,
            Address = user.Address,
            Department = user.Department,
            LicencePlate = user.LicencePlate
        };

        return userDTO;
    }

    // PUT: api/User/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{userid}")]
    public async Task<IActionResult> PutUser(int? userid, User user)
    {
        if (userid != user.UserId)
        {
            return BadRequest();
        }

        _context.Entry(user).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!UserExists(userid))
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

    // POST: api/User
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<UserDTO>> PostUser(User user)
    {
        var passwordHasher = new PasswordHasher<User>();
        user.Password = passwordHasher.HashPassword(user, user.Password);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        UserDTO newUser = new UserDTO
        {
            Username = user.Username,
            Role = user.Role,
            Address = user.Address,
            Department = user.Department,
            LicencePlate = user.LicencePlate
        };

        return CreatedAtAction("GetUser", new { userid = user.UserId }, newUser);
    }

    // DELETE: api/User/5
    [Authorize]
    [HttpDelete("{userid}")]
    public async Task<IActionResult> DeleteUser(int? userid)
    {
        var role = User.FindFirst("Role")?.Value;
        var tokenId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

        //assistants can delete all, users can only delete their own
        if (role != "StoreAssistant" && tokenId != userid)
        {
            Forbid();
        }

        var user = await _context.Users.FindAsync(userid);
        if (user == null)
        {
            return NotFound();
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool UserExists(int? userid)
    {
        return _context.Users.Any(e => e.UserId == userid);
    }
}
