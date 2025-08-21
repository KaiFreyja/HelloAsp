using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyASPMVC.DB;
using MyASPMVC.Models;

namespace MyASPMVC.Controllers.APIs
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        public RoleApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetRole()
        {
            return Ok(_context.Roles.ToArray());
        }
    }
}
