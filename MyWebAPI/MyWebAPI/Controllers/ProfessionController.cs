using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebAPI.Model;

namespace MyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessionController : BaseController
    {
        private readonly AppDbContext _context;
        public ProfessionController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Profession>>> GetProfessions()
        {
            return await _context.Professions.ToListAsync();
        }

        [HttpGet("{pid}")]
        public async Task<ActionResult<Profession>> GetProfession(int pid)
        {
            var profession = await _context.Professions.FindAsync(pid);
            if (profession == null)
            {
                return NotFound();
            }
            return profession;
        }
    }
}
