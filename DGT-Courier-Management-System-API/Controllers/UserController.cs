using DGT_Courier_Management_System_API.Models;
using DGT_Courier_Management_System_API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DGT_Courier_Management_System_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

      
        public UserController(UserService userService)
        {
            _userService = userService;
        }

        // Register API
        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            var result = _userService.Register(user);
            return Ok(result);
        }

        // Login API
        [HttpPost("login")]
        public IActionResult Login(UserLoginDto loginDto)
        {
            var result = _userService.Login(loginDto);
            if (result == "Login Successful")
            {
                return Ok(result);
            }
            return Unauthorized(result);
        }
    }
}
