using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MachineManagementAPI.Data;
using MachineManagementAPI.Models;

namespace MachineManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComponentOperationMasterController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComponentOperationMasterController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.ComponentOperationMasters
                .Include(c => c.Component)
                .Include(c => c.Machine)
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var operation = await _context.ComponentOperationMasters
                .Include(c => c.Component)
                .Include(c => c.Machine)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (operation == null)
                return NotFound();

            return Ok(operation);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ComponentOperationMaster model)
        {
            _context.ComponentOperationMasters.Add(model);
            await _context.SaveChangesAsync();

            var saved = await _context.ComponentOperationMasters
                .Include(c => c.Component)
                .Include(c => c.Machine)
                .FirstOrDefaultAsync(o => o.Id == model.Id);

            return Ok(saved);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] ComponentOperationMaster model)
        {
            var op = await _context.ComponentOperationMasters.FindAsync(id);
            if (op == null) return NotFound();

            op.ComponentId = model.ComponentId;
            op.MachineId = model.MachineId;
            op.OperationCode = model.OperationCode;
            op.OperationName = model.OperationName;
            op.OperationDescription = model.OperationDescription;
            op.OperationType = model.OperationType;

            await _context.SaveChangesAsync();

            var updated = await _context.ComponentOperationMasters
                .Include(c => c.Component)
                .Include(c => c.Machine)
                .FirstOrDefaultAsync(o => o.Id == id);

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var op = await _context.ComponentOperationMasters.FindAsync(id);
            if (op == null) return NotFound();

            _context.ComponentOperationMasters.Remove(op);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
