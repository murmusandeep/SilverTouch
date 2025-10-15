namespace Shared.DataTransferObject
{
    public class EmployeeProjectSummaryDto
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? DepartmentName { get; set; }
        public int ProjectCount { get; set; }
    }
}
