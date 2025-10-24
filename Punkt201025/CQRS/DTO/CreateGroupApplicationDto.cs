namespace Punkt201025.CQRS.DTO
{
    public class CreateGroupApplicationDto
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Purpose { get; set; } = null!;
        public int DepartmentId { get; set; }
        public int EmployeeId { get; set; }
        public string ApplicantEmail { get; set; } = null!;
        public List<GroupContactDto> Contacts { get; set; } = new();
    }
}
