
using Microsoft.AspNetCore.Mvc;
using MyApi.Data;
using MyApi.Models;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UserController(AppDbContext context)
        {
            _context = context;
            if (!_context.Users.Any())
            {
                _context.Users.AddRange(
                    new User{Name="imen", Email="imen@gmail.com"},
                    new User {Name="marwa", Email="marwa@gmail.com"}
                );
                _context.SaveChanges();

            }
        }
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users=_context.Users.ToList();
            return Ok(users);
        }
    }
}