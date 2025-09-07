using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeetingRoomsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MeetingRoomsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/MeetingRooms
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MeetingRoom>>> GetRooms()
        {
            return await _context.MeetingRooms.ToListAsync();
        }

        // POST: api/MeetingRooms
        [HttpPost]
        public async Task<ActionResult<MeetingRoom>> AddRoom(MeetingRoom room)
        {
            _context.MeetingRooms.Add(room);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetRooms), new { id = room.Id }, room);
        }

        // PUT: api/MeetingRooms/3/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateRoomStatus(int id, [FromBody] RoomStatus status)
        {
            var room = await _context.MeetingRooms.FindAsync(id);
            if (room == null)
                return NotFound();

            room.Status = status;
            await _context.SaveChangesAsync();
            return Ok($"Salon durumu {status} olarak güncellendi.");
        }
    }
}

