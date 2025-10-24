namespace Punkt201025.Models
{
    public class Status
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Code { get; set; } = null!;

        public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
