namespace ShopTARpe25.Core.Dto
{
    public class RegistrationDto
    {
        public Guid? Id { get; set; }
        public Guid SchoolEventId { get; set; }
        public string? StudentName { get; set; }
        public string? Email { get; set; }
        public bool IsWaiting { get; set; }
        public DateTime? RegisteredAt { get; set; }
    }
}