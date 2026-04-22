using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SalesPerformance.API.Data;
using SalesPerformance.API.Models;

namespace SalesPerformance.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DbHelper _db;

        public AuthController(DbHelper db) 
        {
            _db = db;
        }

        [HttpPost("login")]
        public IActionResult Login(UserLogin login)
        {
            string query = @"SELECT UserId, Username, Role 
                             FROM Users 
                             WHERE Username = @Username AND Password = @Password";
            SqlParameter[] parameters =
            {
                new SqlParameter("@Username",login.Username),
                new SqlParameter("@Password",login.Password)
            };

            var result = _db.ExecuteQuery(query, parameters);

            if(result.Rows.Count == 0)
            {
                return Unauthorized("Invalid Username or Password");
            }

            return Ok(new
            {
                UserId = result.Rows[0]["UserId"],
                Username = result.Rows[0]["Username"],
                Role = result.Rows[0]["Role"]
            });
        }

    }
}
