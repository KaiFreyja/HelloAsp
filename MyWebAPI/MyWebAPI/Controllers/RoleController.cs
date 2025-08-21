using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebAPI.DTO;
using MyWebAPI.Model;
using System.Security.Principal;

namespace MyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : BaseController
    {
        private readonly AppDbContext _context;
        public RoleController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles()
        {
            return await _context.Roles.ToListAsync();
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Role>>> GetRolesAllData()
        {
            var roles = from r in _context.Roles
                        join p in _context.Professions on r.pid equals p.pid
                        join g in _context.Genders on r.gid equals g.gid
                        orderby r.rarity descending,r.rid ascending
                       
                        select new RoleDto
                        {
                            rid = r.rid,
                            name = r.name,
                            description = r.description,
                            rarity = r.rarity,
                            pid = r.pid,
                            gid = r.gid,
                            created_at = r.created_at,
                            updated_at = r.updated_at,
                            seq = r.seq,
                            isOn = r.isOn,
                            profession_name = p.name,
                            gender_name = g.name,
                        };

            return Ok(await roles.ToArrayAsync());
        }

        [HttpGet("all2")]
        public async Task<ActionResult<ApiResponseDto>> GetRoleAllData2()
        {
            var roles = await(from r in _context.Roles
                              select r).ToArrayAsync();

            var genders = await (from r in _context.Roles
                                 join g in _context.Genders on r.gid equals g.gid
                                 select g).Distinct().ToArrayAsync();
                          
            var professions = await (from r in _context.Roles
                              join p in _context.Professions on r.pid equals p.pid
                              select p).Distinct().ToArrayAsync();

            var rt = new Dictionary<string, object>();
            rt.Add("gender", genders);
            rt.Add("profession",professions);
            var result = new ApiResponseDto()
            {
                record = roles,
                rt = rt
            };

            return result;
        }

        [HttpGet("{rid}")]
        public async Task<ActionResult<Role>> GetRole(int rid)
        {
            var role = await _context.Roles.FindAsync(rid);
            if (role == null)
            {
                return NotFound();
            }
            return role;
        }
    }
}
