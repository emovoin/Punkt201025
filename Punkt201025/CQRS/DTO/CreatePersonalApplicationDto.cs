namespace Punkt201025.CQRS.DTO
{
    public class CreatePersonalApplicationDto
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Purpose { get; set; } = null!;
        public int DepartmentId { get; set; }
        public int EmployeeId { get; set; }
        public string ApplicantEmail { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Organization { get; set; }
        public DateOnly BirthDate { get; set; }
        public string PassportSeries { get; set; } = null!;
        public string PassportNumber { get; set; } = null!;
    }
}
