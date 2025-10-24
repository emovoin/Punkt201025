namespace Punkt201025.Models
{
    public class Groupapplicationcontact
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        public string ContactName { get; set; } = null!;

        public string ContactEmail { get; set; } = null!;

        public string? ContactPhone { get; set; }

        public string? Organization { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual Application Application { get; set; } = null!;
    }
}
