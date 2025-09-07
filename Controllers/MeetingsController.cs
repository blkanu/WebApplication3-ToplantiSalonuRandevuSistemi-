using WebApplication3.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeetingsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public MeetingsController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Meeting>>> GetMeetings()
        {
            return await _context.Meetings
                .Include(m => m.Room)
                .Include(m => m.Owner)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Meeting>> GetMeeting(int id)
        {
            var meeting = await _context.Meetings
                .Include(m => m.Room)
                .Include(m => m.Owner)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (meeting == null)
                return NotFound();

            return meeting;
        }

        [HttpPost]
        public async Task<ActionResult<Meeting>> CreateMeeting(Meeting meeting)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var room = await _context.MeetingRooms.FindAsync(meeting.RoomId);
            if (room == null)
                return BadRequest("Toplantı salonu bulunamadı.");

            if (room.Status != RoomStatus.Aktif)
                return BadRequest("Seçilen toplantı salonu şu anda aktif değil.");

            bool isSpecialDay = await _context.SpecialDays.AnyAsync(s => s.Date == meeting.Date.Date);
            if (isSpecialDay)
                return BadRequest("Seçilen gün özel gündür, toplantı alınamaz.");

            var owner = await _context.Users.FindAsync(meeting.OwnerId);
            if (owner == null)
                return BadRequest("Toplantı sahibi geçersiz.");

            bool isUstMakam = owner.Role == Role.UstMakam;

            foreach (var slot in meeting.TimeSlots)
            {
                var overlappingMeetings = await _context.MeetingTimeSlots
                    .Include(ts => ts.Meeting)
                    .Where(ts =>
                        ts.Meeting.RoomId == meeting.RoomId &&
                        ts.Meeting.Date == meeting.Date &&
                        ts.Meeting.Status == MeetingStatus.Onaylandi &&
                        slot.StartTime < ts.EndTime &&
                        slot.EndTime > ts.StartTime)
                    .Select(ts => ts.Meeting)
                    .Distinct()
                    .ToListAsync();

                if (overlappingMeetings.Any() && !isUstMakam)
                    return BadRequest($"Seçilen saat aralığı ({slot.StartTime}-{slot.EndTime}) dolu.");

                if (isUstMakam)
                {
                    foreach (var oldMeeting in overlappingMeetings)
                    {
                        oldMeeting.Status = MeetingStatus.Iptal;
                        // TODO: Bildirim eklenecek
                    }
                }
            }

            _context.Meetings.Add(meeting);
            await _context.SaveChangesAsync();

            await _emailService.SendEmailAsync(
                owner.Email,
                "Toplantı Randevusu Alındı",
                $"Sayın {owner.Name},<br><br>{meeting.Date:dd.MM.yyyy} tarihinde {meeting.TimeSlots.Count} saatlik toplantı randevunuz alınmıştır.<br><br>Toplantı Gündemi: <strong>{meeting.Agenda}</strong>");

            return CreatedAtAction(nameof(GetMeeting), new { id = meeting.Id }, meeting);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMeeting(int id, [FromBody] Meeting updatedMeeting)
        {
            if (id != updatedMeeting.Id)
                return BadRequest("ID uyuşmuyor.");

            var existingMeeting = await _context.Meetings.FindAsync(id);
            if (existingMeeting == null)
                return NotFound("Toplantı bulunamadı.");

            existingMeeting.Date = updatedMeeting.Date;
            existingMeeting.StartTime = updatedMeeting.StartTime;
            existingMeeting.EndTime = updatedMeeting.EndTime;
            existingMeeting.RoomId = updatedMeeting.RoomId;
            existingMeeting.Agenda = updatedMeeting.Agenda;
            existingMeeting.Title = updatedMeeting.Title;

            await _context.SaveChangesAsync();
            return Ok(existingMeeting);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMeeting(int id)
        {
            var meeting = await _context.Meetings.FindAsync(id);
            if (meeting == null)
                return NotFound("Toplantı bulunamadı.");

            _context.Meetings.Remove(meeting);
            await _context.SaveChangesAsync();

            return Ok("Toplantı silindi.");
        }

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> ApproveMeeting(int id)
        {
            var meeting = await _context.Meetings

            .Include(m => m.Owner)
            .FirstOrDefaultAsync(m => m.Id == id);

            if (meeting == null)
                return NotFound();

            if (meeting.Status != MeetingStatus.Beklemede)
                return BadRequest("Sadece 'Beklemede' durumundaki toplantılar onaylanabilir.");

            meeting.Status = MeetingStatus.Onaylandi;
            await _context.SaveChangesAsync();

            // E-posta bildirimi gönder
            await _emailService.SendEmailAsync(
                meeting.Owner.Email,
                "Toplantınız Onaylandı",
                $"Sayın {meeting.Owner.Name},<br><br>{meeting.Date:dd.MM.yyyy} tarihli toplantınız onaylanmıştır.<br><br>Toplantı Gündemi: <strong>{meeting.Agenda}</strong>");

            return Ok("Toplantı onaylandı.");
        }

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> RejectMeeting(int id)
        {
            var meeting = await _context.Meetings
                .Include(m => m.Owner)
                .FirstOrDefaultAsync(m => m.Id == id);


            if (meeting == null)
                return NotFound();

            if (meeting.Status != MeetingStatus.Beklemede)
                return BadRequest("Sadece 'Beklemede' durumundaki toplantılar reddedilebilir.");

            meeting.Status = MeetingStatus.Reddedildi;
            await _context.SaveChangesAsync();

            await _emailService.SendEmailAsync(
            meeting.Owner.Email,
            "Toplantınız Reddedildi",
            $"Sayın {meeting.Owner.Name},<br><br>{meeting.Date:dd.MM.yyyy} tarihli toplantı talebiniz reddedilmiştir."
             );

            return Ok("Toplantı reddedildi.");
        }

        [HttpPost("{id}/decisions")]
        public async Task<IActionResult> AddDecision(int id, [FromBody] MeetingDecision decision)
        {
            var meeting = await _context.Meetings.FindAsync(id);
            if (meeting == null)
                return NotFound("Toplantı bulunamadı.");

            decision.MeetingId = meeting.Id;
            _context.MeetingDecisions.Add(decision);
            await _context.SaveChangesAsync();

            return Ok(decision);
        }

        [HttpGet("{id}/decisions")]
        public async Task<IActionResult> GetDecisions(int id)
        {
            var decisions = await _context.MeetingDecisions
                .Where(d => d.MeetingId == id)
                .ToListAsync();

            return Ok(decisions);
        }
    }
}

