namespace Punkt201025.CQRS.DTO
{
    public class ApplicationDto
    {
        public int Id { get; set; }
        public string ApplicationType { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string? RejectionReason { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Purpose { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public string ApplicantEmail { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
    }
}
