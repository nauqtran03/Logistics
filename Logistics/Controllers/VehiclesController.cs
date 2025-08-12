using Logistics.Datas;
using Logistics.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiclesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public VehiclesController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Models.Vehicles>>> GetVehicles()
        {
            return await _context.Vehicles.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Models.Vehicles>> GetVehicle(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return NotFound();
            }
            return Ok(vehicle);
        }
        [HttpPost]
        public async Task<ActionResult<Vehicles>> CreateVehicles(Vehicles vehicles)
        {
            _context.Vehicles.Add(vehicles);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetVehicle), new { id = vehicles.Id }, vehicles);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Vehicles>> UpdateVehicles(int id, Vehicles vehicles)
        {
            if (id != vehicles.Id)
            {
                return BadRequest();
            }
            _context.Entry(vehicles).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<Vehicles>> DeleteVehicles(int id)
        {
            var vehicles = await _context.Vehicles.FindAsync(id);
            if (vehicles == null)
            {
                return NotFound();
            }
            _context.Vehicles.Remove(vehicles);
            await _context.SaveChangesAsync();
            return Ok(vehicles);

        }
    }
}
