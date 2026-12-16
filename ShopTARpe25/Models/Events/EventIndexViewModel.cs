namespace ShopTARpe25.Models.Events
{
    public class EventIndexViewModel
    {
        public Guid? Id { get; set; }
        public string? Title { get; set; }
        public string? Location { get; set; }
        public DateTime StartsAt { get; set; }
        public int MaxParticipants { get; set; }
    }
}