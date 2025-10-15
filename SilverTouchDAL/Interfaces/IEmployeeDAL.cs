using SilverTouchDAL.Models;

namespace SilverTouchDAL.Interfaces
{
    public interface IEmployeeDAL
    {
        IQueryable<VwEmployeeDetail> GetAllEmployeesAsync();
        IQueryable<Employee> GetEmployees();
        Task<List<VwEmployeeDetail>> GetEmployeesByDepartmentAsync(int departmentId);
        Task<bool> HasEmployeesEmailExistAsync(string email);
        Task<int> AddNewEmployeeAsync(Employee employee);
        Task<Employee?> GetEmployeeByIdAsync(int id);
        Task<IEnumerable<EmployeeProjectSummaryView>> GetEmployeeProjectSummaryAsync();
    }
}
