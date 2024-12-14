using DGT_Courier_Management_System_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace DGT_Courier_Management_System_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly DatabaseHelper _dbHelper;

        public UserController(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            using (var connection = _dbHelper.GetConnection())
            {
                connection.Open();
                var query = "INSERT INTO Users (Name, Email, Password, Role) VALUES (@Name, @Email, @Password, @Role)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", user.Name);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@Password", user.Password);
                    command.Parameters.AddWithValue("@Role", user.Role);

                    command.ExecuteNonQuery();
                }
            }

            return Ok("User Registered Successfully");
        }

        [HttpPost("login")]
        public IActionResult Login(UserLoginDto loginDto)
        {
            using (var connection = _dbHelper.GetConnection())
            {
                connection.Open();
                var query = "SELECT * FROM Users WHERE Email = @Email AND Password = @Password";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", loginDto.Email);
                    command.Parameters.AddWithValue("@Password", loginDto.Password);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return Ok("Login Successful");
                        }
                        else
                        {
                            return Unauthorized("Invalid Credentials");
                        }
                    }
                }
            }
        }
    }

}
