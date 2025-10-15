using Microsoft.EntityFrameworkCore;
using SilverTouchDAL.Data;
using SilverTouchDAL.Interfaces;
using SilverTouchDAL.Models;

namespace SilverTouchDAL
{
    public class DepartmentDAL : IDepartmentDAL
    {
        private readonly EmployeeDbContext _employeeDbContext;

        public DepartmentDAL(EmployeeDbContext employeeDbContext)
        {
            _employeeDbContext = employeeDbContext;
        }

        public IQueryable<Department> GetDepartmentsAsync()
        {
            return _employeeDbContext.Departments.AsNoTracking();
        }
    }
}
