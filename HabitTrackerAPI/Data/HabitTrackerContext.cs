using Microsoft.EntityFrameworkCore;
using HabitTrackerAPI.Models;

namespace HabitTrackerAPI.Data
{
    public class HabitTrackerContext : DbContext
    {
        public HabitTrackerContext(DbContextOptions<HabitTrackerContext> options)
            : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Habit> Habits { get; set; }
        public DbSet<Journal> Journals { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }

    }
}
