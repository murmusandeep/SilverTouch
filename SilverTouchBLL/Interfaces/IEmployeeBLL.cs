using Shared.DataTransferObject;

namespace SilverTouchBLL.Interfaces
{
    public interface IEmployeeBLL
    {
        Task<List<EmployeeDetailDto>> GetAllEmployeesAsync();
        Task<PagedResultDto<EmployeeDto>> FilterEmployeesAsync(EmployeeFilterParams filter);
        Task<IEnumerable<EmployeeDetailDto>> GetEmployeesByDepartmentAsync(int departmentId);
        Task<int> AddNewEmployeeAsync(CreateEmployeeDto dto);
        Task<EmployeeDetailDto> GetEmployeeByIdAsync(int id);
        Task<IEnumerable<EmployeeProjectSummaryDto>> GetEmployeeProjectSummaryAsync();
    }
}
