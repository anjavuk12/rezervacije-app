using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RezervacijeApi.Data;
using RezervacijeApi.Models;

namespace RezervacijeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RezervacijeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RezervacijeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rezervacija>>> Get()
        {
            return await _context.Rezervacije.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Rezervacija>> Post(Rezervacija rezervacija)
        {
            _context.Rezervacije.Add(rezervacija);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = rezervacija.Id }, rezervacija);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rez = await _context.Rezervacije.FindAsync(id);
            if (rez == null) return NotFound();

            _context.Rezervacije.Remove(rez);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}