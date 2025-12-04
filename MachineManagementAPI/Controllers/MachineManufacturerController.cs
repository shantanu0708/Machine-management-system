using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MachineManagementAPI.Data;
using MachineManagementAPI.Models;

namespace MachineManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MachineManufacturerController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MachineManufacturerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.MachineManufacturers.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var manufacturer = await _context.MachineManufacturers.FindAsync(id);
            if (manufacturer == null) return NotFound();
            return Ok(manufacturer);
        }

        [HttpPost]
        public async Task<IActionResult> Create(MachineManufacturer model)
        {
            _context.MachineManufacturers.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, MachineManufacturer model)
        {
            var manufacturer = await _context.MachineManufacturers.FindAsync(id);
            if (manufacturer == null) return NotFound();
            manufacturer.Name = model.Name;
            await _context.SaveChangesAsync();
            return Ok(manufacturer);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var manufacturer = await _context.MachineManufacturers.FindAsync(id);
            if (manufacturer == null) return NotFound();
            _context.MachineManufacturers.Remove(manufacturer);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
