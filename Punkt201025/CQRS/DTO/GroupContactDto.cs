namespace Punkt201025.CQRS.DTO
{
    public class GroupContactDto
    {
        public string ContactName { get; set; } = null!;
        public string ContactEmail { get; set; } = null!;
        public string? ContactPhone { get; set; }
        public string? Organization { get; set; }
    }
}
