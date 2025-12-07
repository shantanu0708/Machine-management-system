using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MachineManagementAPI.Data;
using MachineManagementAPI.Models;

namespace MachineManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MachineMasterController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MachineMasterController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var machines = await _context.MachineMasters
                .Include(m => m.Manufacturer)
                .Include(m => m.Location)
                .ToListAsync();
            return Ok(machines);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var machine = await _context.MachineMasters
                .Include(m => m.Manufacturer)
                .Include(m => m.Location)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (machine == null) return NotFound();
            return Ok(machine);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MachineMaster model)
        {
            _context.MachineMasters.Add(model);
            await _context.SaveChangesAsync();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, MachineMaster model)
        {
            var machine = await _context.MachineMasters.FindAsync(id);
            if (machine == null) return NotFound();

            machine.MachineName = model.MachineName;
            machine.MachineSerialNumber = model.MachineSerialNumber;
            machine.MachineManufacturerId = model.MachineManufacturerId;
            machine.MachineModel = model.MachineModel;
            machine.YearOfManufacture = model.YearOfManufacture;
            machine.TypeOfMachine = model.TypeOfMachine;
            machine.LocationId = model.LocationId;

            await _context.SaveChangesAsync();
            return Ok(machine);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var machine = await _context.MachineMasters.FindAsync(id);
            if (machine == null) return NotFound();

            _context.MachineMasters.Remove(machine);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
