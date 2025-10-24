using Punkt201025.DB;

namespace Punkt201025.Models
{
    public class Application
    {
        public int Id { get; set; }

        public int ApplicationTypeId { get; set; }

        public int StatusId { get; set; }

        public string? RejectionReason { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public string Purpose { get; set; } = null!;

        public int DepartmentId { get; set; }

        public int EmployeeId { get; set; }

        public string ApplicantEmail { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public virtual Applicationtype ApplicationType { get; set; } = null!;

        public virtual Department Department { get; set; } = null!;

        public virtual Employee Employee { get; set; } = null!;

        public virtual ICollection<Groupapplicationcontact> Groupapplicationcontacts { get; set; } = new List<Groupapplicationcontact>();

        public virtual Personalvisitor? Personalvisitor { get; set; }

        public virtual Status Status { get; set; } = null!;
    }
}
