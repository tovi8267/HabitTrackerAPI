using System;

namespace HabitTrackerAPI.Models
{
    public class Journal
    {
        public int Id { get; set; }
        public int HabitId { get; set; }
        public DateTime Date { get; set; }
        public bool success { get; set; }
    }
}
