namespace Shared.DataTransferObject
{
    public class EmployeeDto
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public decimal Salary { get; set; }
        public DateOnly DateOfJoining { get; set; }
        public bool IsActive { get; set; }
    }
}
