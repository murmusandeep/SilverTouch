using SilverTouchDAL.Models;

namespace SilverTouchDAL.Interfaces
{
    public interface IDepartmentDAL
    {
        IQueryable<Department> GetDepartmentsAsync();
    }
}
