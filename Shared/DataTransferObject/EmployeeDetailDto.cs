namespace Shared.DataTransferObject
{
    public class EmployeeDetailDto
    {
        public int EmployeeId { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public int? DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public decimal Salary { get; set; }

        public string? DateOfJoiningFormatted { get; set; }

        public DateOnly DateOfJoining { get; set; }

        public bool IsActive { get; set; }

        public string? AssignedProjects { get; set; }
    }
}
