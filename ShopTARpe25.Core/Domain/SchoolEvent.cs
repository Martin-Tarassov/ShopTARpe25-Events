namespace ShopTARpe25.Core.Domain
{
    public class SchoolEvent
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string? Location { get; set; }
        public DateTime StartsAt { get; set; }
        public int MaxParticipants { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
    }
}