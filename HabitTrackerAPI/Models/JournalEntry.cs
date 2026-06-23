namespace HabitTrackerAPI.Models
{
    public class JournalEntry
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public bool IsCompleted {  get; set; }
        public int HabitId {  get; set; }
        public Habit Habit { get; set; }
    }
}
