using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HabitTrackerAPI.Data;
using HabitTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JournalController : ControllerBase
    {
        private readonly HabitTrackerContext _context;

        public JournalController(HabitTrackerContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JournalEntry>>> GetEntries()
        {
            return await _context.JournalEntries.Include(j => j.Habit).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<JournalEntry>> GetEntry(int id)
        {
            var entry = await _context.JournalEntries.Include(j => j.Habit).FirstOrDefaultAsync(j =>  j.Id == id);

            if(entry == null)
            {
                return NotFound();
            }
            return entry;
        }

        [HttpPost]
        public async Task<ActionResult<JournalEntry>> PostEntry(JournalEntry entry)
        {
            _context.JournalEntries.Add(entry);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEntry), new {id = entry.Id}, entry);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEntry(int id)
        {
            var entry = await _context.JournalEntries.FindAsync(id);
            if(entry == null)
            {
                return NotFound();
            }

            _context.JournalEntries.Remove(entry);
            await _context.SaveChangesAsync();

            return NoContent();
        }


    }
}
