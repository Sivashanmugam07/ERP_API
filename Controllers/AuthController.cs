using ERP.API.Data;
using ERP.API.DTOs;
using ERP.API.Models;
using ERP.API.Services;
using Microsoft.AspNetCore.Mvc;


namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ERPDbContext _context;
        private readonly PermissionService _permissionService;


        public AuthController(ERPDbContext context, PermissionService permissionService)
        {
            _context = context;
            _permissionService = permissionService;
        }

        [HttpPost("register")]
        public IActionResult Register(
     User user,
     PasswordService passwordService)
        {

            user.PasswordHash =
                passwordService.HashPassword(
                    user,
                    user.PasswordHash
                );


            _context.Users.Add(user);

            _context.SaveChanges();


            return Ok(new
            {
                message = "User Registered"
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
      LoginDto user,
      PasswordService passwordService)
        {

            var existingUser =
                _context.Users
                .FirstOrDefault(x =>
                    x.Username == user.Username
                );


            if (existingUser == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid Username or Password"
                });
            }


            bool isValid = passwordService.VerifyPassword(existingUser,
    user.Password
 );


            if (isValid)
            {
                var permissions = await _permissionService.GetEffectivePermissions(existingUser.UserId);

                return Ok(new
                {
                    status = true,
                    message = "Login Success",
                    userId = existingUser.UserId,
                    username = existingUser.Username,
                    permissions = permissions
                });
            }


            return Unauthorized(new
            {
                status = false,
                message = "Invalid Username or Password"
            });

        }


    }
}