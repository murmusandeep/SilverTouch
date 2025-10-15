namespace Shared.DataTransferObject
{
    public class EmployeeFilterParams
    {
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public bool? IsActive { get; set; }
        public int? DepartmentId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? Search { get; set; }
        public string SortBy { get; set; } = "EmployeeID";
        public bool SortDesc { get; set; } = false;
    }
}
