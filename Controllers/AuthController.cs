using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementAPI;
using OrderManagementAPI.Models;
using OrderManagementAPI.DTOs;



[Route("api/[controller]")]
[ApiController]
public class AuthController : Controller
{
    private readonly AppDbContext _context;
    private readonly TokenService _tokenService;
    public AuthController(AppDbContext context, TokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    //https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn?view=aspnetcore-10.0
    //https://learn.microsoft.com/en-us/aspnet/core/security/authorization/secure-data?view=aspnetcore-10.0

    //POST : api/Auth/username/password
    [HttpPost("{username}/{password}")]
    public async Task<ActionResult<UserLoginDTO>> AuthenticateUser(string username, string password)
    {
        User user = await _context.Users.FirstOrDefaultAsync(user => user.Username == username);

        if (user == null)
        {
            return Unauthorized("Invalid email or password");
        }

        var passwordHasher = new PasswordHasher<User>();
        if (passwordHasher.VerifyHashedPassword(user, user.Password, password) == PasswordVerificationResult.Success)
        {
            //generate token
            var token = _tokenService.GenerateToken(user);
            var userLoginDTO = new UserLoginDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Role = user.Role,
                Address = user.Address,
                Department = user.Department,
                LicencePlate = user.LicencePlate,
                Token = token
            };
            return userLoginDTO;

        }

        return Unauthorized("Invalid email or password");
    }
}
