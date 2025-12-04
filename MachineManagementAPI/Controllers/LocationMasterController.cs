using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MachineManagementAPI.Data;
using MachineManagementAPI.Models;

namespace MachineManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocationMasterController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LocationMasterController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.LocationMasters
                .Include(l => l.Machines)
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var location = await _context.LocationMasters
                .Include(l => l.Machines)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (location == null)
                return NotFound();

            return Ok(location);
        }

        [HttpPost]
        public async Task<IActionResult> Create(LocationMaster model)
        {
            _context.LocationMasters.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, LocationMaster model)
        {
            var location = await _context.LocationMasters.FindAsync(id);

            if (location == null)
                return NotFound();

            location.Name = model.Name;
            location.Latitude = model.Latitude;
            location.Longitude = model.Longitude;

            await _context.SaveChangesAsync();

            return Ok(location);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var location = await _context.LocationMasters.FindAsync(id);

            if (location == null)
                return NotFound();

            _context.LocationMasters.Remove(location);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
