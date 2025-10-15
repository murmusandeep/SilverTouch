using Shared.DataTransferObject;

namespace SilverTouchBLL.Interfaces
{
    public interface IDepartmentBLL
    {
        Task<List<DepartmentDto>> GetAllDepartmentsAsync();
    }
}
