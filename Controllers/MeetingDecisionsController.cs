using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication3.Data;
using WebApplication3.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeetingDecisionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MeetingDecisionsController(AppDbContext context)
        {
            _context = context;
        }
        //Kararları listeleme
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MeetingDecision>>> GetAll()
        {
            return await _context.MeetingDecisions
                .Include(d => d.Meeting)
                .ToListAsync();
        }

        // 2. Karar ekleme
        [HttpPost]
        public async Task<ActionResult<MeetingDecision>> Create(MeetingDecision decision)
        {
            _context.MeetingDecisions.Add(decision);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = decision.Id }, decision);
        }

        // 3. Kararları id ile getirme (ekleme sonrası için gerekli)
        [HttpGet("{id}")]
        public async Task<ActionResult<MeetingDecision>> GetById(int id)
        {
            var decision = await _context.MeetingDecisions.FindAsync(id);
            if (decision == null)
                return NotFound();

            return decision;
        }

        // 4. Karar güncelleme
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MeetingDecision updated)
        {
            if (id != updated.Id)
                return BadRequest();

            _context.Entry(updated).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 5. Karar silme
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var decision = await _context.MeetingDecisions.FindAsync(id);
            if (decision == null)
                return NotFound();

            _context.MeetingDecisions.Remove(decision);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}


