using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MachineManagementAPI.Data;
using MachineManagementAPI.Models;

namespace MachineManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComponentMasterController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComponentMasterController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.ComponentMasters
                .Include(c => c.Customer)
                .Include(c => c.Operations)
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var component = await _context.ComponentMasters
                .Include(c => c.Customer)
                .Include(c => c.Operations)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (component == null) return NotFound();
            return Ok(component);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ComponentMaster model)
        {
            _context.ComponentMasters.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, ComponentMaster model)
        {
            var component = await _context.ComponentMasters.FindAsync(id);
            if (component == null) return NotFound();

            component.ComponentName = model.ComponentName;
            component.PartNo = model.PartNo;
            component.ECN = model.ECN;
            component.CustomerId = model.CustomerId;

            await _context.SaveChangesAsync();
            return Ok(component);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var component = await _context.ComponentMasters.FindAsync(id);
            if (component == null) return NotFound();

            _context.ComponentMasters.Remove(component);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
