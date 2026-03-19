using AspNetCore_CRUD_Relation.Data;
using AspNetCore_CRUD_Relation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetCore_CRUD_Relation.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles()
        {
            return await _context.Roles
                .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Role>> GetRole(int id)
        {
            var role = await _context.Roles
                .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
            {
                return NotFound($"Role #{id} tapılmadı");
            }

            return role;
        }


        [HttpPost]
        public async Task<ActionResult<Role>> AddRole(Role role)
        {
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(AddRole), new { id = role.Id }, role);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Role role)
        {
            if (id != role.Id)
            {
                return BadRequest("ID uyğunsuzluğu");
            }

            var existingRole = await _context.Roles.FirstOrDefaultAsync(r => r.Id == id);

            if (existingRole == null)
            {
                return NotFound($"Role #{id} tapılmadı");
            }

            existingRole.Name = role.Name;
            existingRole.Description = role.Description;

            //_context.Roles.Update(existingRole);
            //await _context.SaveChangesAsync();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoleExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var role = await _context.Roles
                .Include(r => r.UserRoles)  // Əlaqəli user rolları da silinsin
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
            {
                return NotFound($"Role #{id} tapılmadı");
            }

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("{roleId}/users")]
        public async Task<ActionResult<IEnumerable<User>>> GetUsersInRole(int roleId)
        {
            var role = await _context.Roles
                .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
                .FirstOrDefaultAsync(r => r.Id == roleId);

            if (role == null)
            {
                return NotFound($"Role #{roleId} tapılmadı");
            }

            var users = role.UserRoles.Select(ur => ur.User).ToList();
            return Ok(users);
        }

        [HttpGet("{roleId}/users/count")]
        public async Task<ActionResult<int>> GetUserCountInRole(int roleId)
        {
            var role = await _context.Roles
                .Include(r => r.UserRoles)
                .FirstOrDefaultAsync(r => r.Id == roleId);

            if (role == null)
            {
                return NotFound($"Role #{roleId} tapılmadı");
            }

            return Ok(role.UserRoles.Count);
        }

        private bool RoleExists(int id)
        {
            return _context.Roles.Any(e => e.Id == id);
        }
    }
}
