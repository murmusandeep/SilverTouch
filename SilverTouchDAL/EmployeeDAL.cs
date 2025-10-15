using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SilverTouchDAL.Data;
using SilverTouchDAL.Interfaces;
using SilverTouchDAL.Models;

namespace SilverTouchDAL
{
    public class EmployeeDAL : IEmployeeDAL
    {
        private readonly EmployeeDbContext _employeeDbContext;

        public EmployeeDAL(EmployeeDbContext employeeDbContext)
        {
            _employeeDbContext = employeeDbContext;
        }

        public async Task<int> AddNewEmployeeAsync(Employee employee)
        {
            var param1 = new SqlParameter("@FirstName", employee.FirstName);
            var param2 = new SqlParameter("@LastName", employee.LastName);
            var param3 = new SqlParameter("@Email", employee.Email);
            var param4 = new SqlParameter("@DepartmentID", employee.DepartmentId);
            var param5 = new SqlParameter("@Salary", employee.Salary);
            var param6 = new SqlParameter("@DateOfJoining", employee.DateOfJoining);
            var param7 = new SqlParameter("@IsActive", employee.IsActive);
            var outId = new SqlParameter("@NewEmployeeID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output };

            await _employeeDbContext.Database.ExecuteSqlRawAsync(
                "EXEC sp_AddNewEmployee @FirstName, @LastName, @Email, @DepartmentID, @Salary, @DateOfJoining, @IsActive, @NewEmployeeID OUT",
                param1, param2, param3, param4, param5, param6, param7, outId);

            return (int)outId.Value;
        }

        public IQueryable<VwEmployeeDetail> GetAllEmployeesAsync()
        {
            return _employeeDbContext.VwEmployeeDetails.AsNoTracking();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _employeeDbContext.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmployeeId == id);
        }

        public async Task<IEnumerable<EmployeeProjectSummaryView>> GetEmployeeProjectSummaryAsync()
        {
            var results = new List<EmployeeProjectSummaryView>();
            await using var conn = _employeeDbContext.Database.GetDbConnection();
            await conn.OpenAsync();

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "sp_GetEmployeeProjectSummary";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(new EmployeeProjectSummaryView
                {
                    EmployeeID = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Email = reader.GetString(3),
                    DepartmentName = reader.IsDBNull(4) ? null : reader.GetString(4),
                    ProjectCount = reader.GetInt32(5)
                });
            }

            return results;
        }

        public IQueryable<Employee> GetEmployees()
        {
            return _employeeDbContext.Employees.Include(e => e.Department).AsNoTracking();
        }

        public async Task<List<VwEmployeeDetail>> GetEmployeesByDepartmentAsync(int departmentId)
        {
            return await _employeeDbContext.VwEmployeeDetails
                .FromSqlRaw("EXEC sp_GetEmployeesByDepartment @DepartmentID = {0}", departmentId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> HasEmployeesEmailExistAsync(string email)
        {
            return await _employeeDbContext.Employees.AnyAsync(e => e.Email == email);
        }
    }
}
