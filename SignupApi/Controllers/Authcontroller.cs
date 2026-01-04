using Microsoft.AspNetCore.Mvc;
using SignupApi.Models;
using SignupApi.Services;
using SignupApi.DTO;
namespace SignupApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserStorageService _storage;

        public AuthController(UserStorageService storage)
        {
            _storage = storage;
        }

       [HttpPost("signup")]
        public IActionResult Signup([FromBody] User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var users = _storage.GetAllUsers();

            if (users.Any(u => u.Username == user.Username))
                return BadRequest("Username already exists");
         
            users.Add(user);
            _storage.SaveUsers(users);

            return Ok(user);
        }


        
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest login)
        {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var users = _storage.GetAllUsers();

                var user = users.FirstOrDefault(u =>
                u.Username == login.Username &&
                u.Password == login.Password);

                if (user == null)
                    return Unauthorized("Invalid credentials");

                return Ok(user);
        }
    }
}
