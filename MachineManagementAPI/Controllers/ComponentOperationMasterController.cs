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
                .Include(o => o.Component)
                .Include(o => o.Machine)
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var operation = await _context.ComponentOperationMasters
                .Include(o => o.Component)
                .Include(o => o.Machine)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (operation == null)
                return NotFound();

            return Ok(operation);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ComponentOperationMaster model)
        {
            _context.ComponentOperationMasters.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, ComponentOperationMaster model)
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
            return Ok(op);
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
