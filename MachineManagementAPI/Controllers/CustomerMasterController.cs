using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MachineManagementAPI.Data;
using MachineManagementAPI.Models;

namespace MachineManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerMasterController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerMasterController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.CustomerMasters
                .Include(c => c.Components)
                .ToListAsync();

            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var customer = await _context.CustomerMasters
                .Include(c => c.Components)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CustomerMaster model)
        {
            _context.CustomerMasters.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, CustomerMaster model)
        {
            var customer = await _context.CustomerMasters.FindAsync(id);

            if (customer == null)
                return NotFound();

            customer.Name = model.Name;

            await _context.SaveChangesAsync();

            return Ok(customer);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var customer = await _context.CustomerMasters.FindAsync(id);

            if (customer == null)
                return NotFound();

            _context.CustomerMasters.Remove(customer);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
