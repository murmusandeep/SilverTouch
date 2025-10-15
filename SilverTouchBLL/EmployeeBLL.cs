using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Shared.DataTransferObject;
using Shared.Exceptions;
using SilverTouchBLL.Interfaces;
using SilverTouchDAL.Interfaces;
using SilverTouchDAL.Models;

namespace SilverTouchBLL
{
    public class EmployeeBLL : IEmployeeBLL
    {
        private readonly IEmployeeDAL _employeeDAL;
        private readonly IMapper _mapper;

        public EmployeeBLL(IEmployeeDAL employeeDAL, IMapper mapper)
        {
            _employeeDAL = employeeDAL;
            _mapper = mapper;
        }

        public async Task<int> AddNewEmployeeAsync(CreateEmployeeDto dto)
        {
            if (await _employeeDAL.HasEmployeesEmailExistAsync(dto.Email))
                throw new EmailAlreadyExistsException(dto.Email);

            if (dto.DateOfJoining > DateTime.UtcNow.Date)
                throw new InvalidDateOfJoiningException(dto.DateOfJoining);

            var employee = _mapper.Map<Employee>(dto);

            employee.DateOfJoining = DateOnly.FromDateTime(dto.DateOfJoining);

            int newId = await _employeeDAL.AddNewEmployeeAsync(employee);

            return newId;
        }

        public async Task<PagedResultDto<EmployeeDto>> FilterEmployeesAsync(EmployeeFilterParams filter)
        {
            var q = _employeeDAL.GetEmployees();

            if (filter.MinSalary.HasValue) q = q.Where(e => e.Salary >= filter.MinSalary.Value);
            if (filter.MaxSalary.HasValue) q = q.Where(e => e.Salary <= filter.MaxSalary.Value);
            if (filter.From.HasValue) q = q.Where(e => e.DateOfJoining >= DateOnly.FromDateTime(filter.From.Value));
            if (filter.To.HasValue) q = q.Where(e => e.DateOfJoining <= DateOnly.FromDateTime(filter.To.Value));
            if (filter.IsActive.HasValue) q = q.Where(e => e.IsActive == filter.IsActive.Value);
            if (filter.DepartmentId.HasValue) q = q.Where(e => e.DepartmentId == filter.DepartmentId.Value);
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                q = q.Where(e =>
                    e.FirstName.Contains(filter.Search) ||
                    e.LastName.Contains(filter.Search) ||
                    e.Email.Contains(filter.Search));
            }

            // Sorting
            q = (filter.SortBy?.ToLower()) switch
            {
                "salary" => filter.SortDesc ? q.OrderByDescending(e => e.Salary) : q.OrderBy(e => e.Salary),
                "dateofjoining" => filter.SortDesc ? q.OrderByDescending(e => e.DateOfJoining) : q.OrderBy(e => e.DateOfJoining),
                _ => filter.SortDesc ? q.OrderByDescending(e => e.EmployeeId) : q.OrderBy(e => e.EmployeeId)
            };

            // Paging
            var total = await q.CountAsync();
            var items = await q.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ProjectTo<EmployeeDto>(_mapper.ConfigurationProvider).ToListAsync();

            return new PagedResultDto<EmployeeDto> { Total = total, Page = filter.Page, PageSize = filter.PageSize, Items = items };
        }

        public async Task<List<EmployeeDetailDto>> GetAllEmployeesAsync()
        {
            var query = _employeeDAL.GetAllEmployeesAsync();

            var entities = await query
                .ProjectTo<EmployeeDetailDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return entities;
        }

        public async Task<EmployeeDetailDto> GetEmployeeByIdAsync(int id)
        {
            var employee = await _employeeDAL.GetEmployeeByIdAsync(id);

            if (employee == null)
                throw new EmployeeNotFound(id);

            return _mapper.Map<EmployeeDetailDto>(employee);
        }

        public async Task<IEnumerable<EmployeeProjectSummaryDto>> GetEmployeeProjectSummaryAsync()
        {
            var results = await _employeeDAL.GetEmployeeProjectSummaryAsync();

            var dtoList = _mapper.Map<IEnumerable<EmployeeProjectSummaryDto>>(results);

            return dtoList.OrderBy(r => r.DepartmentName).ThenBy(r => r.EmployeeID);
        }

        public async Task<IEnumerable<EmployeeDetailDto>> GetEmployeesByDepartmentAsync(int departmentId)
        {
            var employees = await _employeeDAL.GetEmployeesByDepartmentAsync(departmentId);

            if (employees == null || !employees.Any())
                throw new EmployeeNotFoundByDepartmentIdException(departmentId);

            return _mapper.Map<IEnumerable<EmployeeDetailDto>>(employees);
        }
    }
}
