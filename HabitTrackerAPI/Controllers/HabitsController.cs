using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HabitTrackerAPI.Data;
using HabitTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HabitsController : ControllerBase
    {
        private readonly HabitTrackerContext _context;
        public HabitsController(HabitTrackerContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Habit>>> GetHabits()
        {
            return await _context.Habits.ToListAsync();
        }

        [HttpGet ("{id}")]
        public async Task<ActionResult<Habit>> GetHabit(int id)
        {
            var habit = await _context.Habits.FindAsync(id);
            if (habit == null)
            {
                return NotFound();
            }
            return habit;
        }

        [HttpPost]
        public async Task<ActionResult<Habit>> PostHabit(Habit habit)
        {
            habit.CreatedDate = DateTime.Now;
            habit.IsActive = true;

            _context.Habits.Add(habit);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetHabit), new {id = habit.Id}, habit);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutHabit(int id, Habit habit)
        {
            if(id != habit.Id)
            {
                return BadRequest();
            }
            _context.Entry(habit).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHabit(int id)
        {
            var habit = await _context.Habits.FindAsync(id);
            if(habit == null)
            {
                return NotFound();
            }

            _context.Habits.Remove(habit);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateHabitStatus(int id, [FromBody] bool IsActive)
        {
            var habit = await _context.Habits.FindAsync(id);
            if(habit == null)
            {
                return NotFound();
            }

            habit.IsActive = IsActive;
            await _context.SaveChangesAsync();
            return Ok(habit);
        }
    }
}
