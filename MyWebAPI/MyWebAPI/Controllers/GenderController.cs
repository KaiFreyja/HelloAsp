using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebAPI.Model;

namespace MyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenderController : BaseController
    {
        private readonly AppDbContext _context;
        public GenderController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Gender>>> GetGenders()
        {
            return await _context.Genders.ToListAsync();
        }

        [HttpGet("{gid}")]
        public async Task<ActionResult<Gender>> GetGender(int gid)
        {
            var gender = await _context.Genders.FindAsync(gid);
            if (gender == null)
            {
                return NotFound();
            }
            return gender;
        }
    }
}
