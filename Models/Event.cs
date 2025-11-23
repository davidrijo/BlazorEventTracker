namespace EventTrackerApp.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public int MaxCapacity { get; set; }
        public int CurrentAttendees { get; set; }
        public bool IsUserAttending { get; set; }
    }
}