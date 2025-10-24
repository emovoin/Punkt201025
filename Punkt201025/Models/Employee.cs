namespace Punkt201025.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public int DepartmentId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

        public virtual Department Department { get; set; } = null!;
    }
}
