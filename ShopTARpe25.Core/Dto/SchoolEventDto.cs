namespace ShopTARpe25.Core.Dto
{
    public class SchoolEventDto
    {
        public Guid? Id { get; set; }
        public string? Title { get; set; }
        public string? Location { get; set; }
        public DateTime StartsAt { get; set; }
        public int MaxParticipants { get; set; }
    }
}