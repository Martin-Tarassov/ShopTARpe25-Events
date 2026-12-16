namespace ShopTARpe25.Models.Events
{
    public class EventDetailsViewModel
    {
        public Guid? Id { get; set; }
        public string? Title { get; set; }
        public string? Location { get; set; }
        public DateTime StartsAt { get; set; }
        public int MaxParticipants { get; set; }
        public List<RegistrationViewModel> Registrations { get; set; }
            = new();
        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }

    }
}