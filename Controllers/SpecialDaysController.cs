using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SpecialDaysController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SpecialDaysController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/SpecialDays
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SpecialDay>>> GetAll()
        {
            return await _context.SpecialDays.OrderBy(s => s.Date).ToListAsync();
        }

        // POST: api/SpecialDays
        [HttpPost]
        public async Task<ActionResult<SpecialDay>> AddSpecialDay(SpecialDay day)
        {
            // Aynı gün zaten var mı kontrol et
            bool exists = await _context.SpecialDays.AnyAsync(s => s.Date.Date == day.Date.Date);
            if (exists)
                return BadRequest("Bu tarih zaten özel gün olarak tanımlanmış.");

            _context.SpecialDays.Add(day);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = day.Id }, day);
        }

        // DELETE: api/SpecialDays/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSpecialDay(int id)
        {
            var day = await _context.SpecialDays.FindAsync(id);
            if (day == null)
                return NotFound();

            _context.SpecialDays.Remove(day);
            await _context.SaveChangesAsync();
            return Ok("Özel gün silindi.");
        }
    }
}

