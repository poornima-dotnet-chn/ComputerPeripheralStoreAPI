using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComputerPeripheralStoreAPI.Data;
using ComputerPeripheralStoreAPI.Models;

namespace ComputerPeripheralStoreAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeripheralsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PeripheralsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/peripherals
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Peripheral>>> GetPeripherals()
        {
            return await _context.Peripherals.ToListAsync();
        }

        // GET: api/peripherals/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Peripheral>> GetPeripheral(int id)
        {
            var peripheral = await _context.Peripherals.FindAsync(id);
            if (peripheral == null)
                return NotFound();
            return peripheral;
        }

        // POST: api/peripherals
        [HttpPost]
        public async Task<ActionResult<Peripheral>> CreatePeripheral(Peripheral peripheral)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Peripherals.Add(peripheral);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPeripheral), new { id = peripheral.Id }, peripheral);
        }

        // PUT: api/peripherals/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePeripheral(int id, Peripheral peripheral)
        {
            if (id != peripheral.Id)
                return BadRequest();

            _context.Entry(peripheral).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Peripherals.Any(p => p.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/peripherals/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePeripheral(int id)
        {
            var peripheral = await _context.Peripherals.FindAsync(id);
            if (peripheral == null)
                return NotFound();

            _context.Peripherals.Remove(peripheral);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
