using Microsoft.AspNetCore.Mvc;
using Shared.DataTransferObject;
using SilverTouchBLL.Interfaces;

namespace SilverTouch.Controllers
{
    public class EmployeesController : BaseApiController
    {
        private readonly IEmployeeBLL _employeeBLL;

        public EmployeesController(IEmployeeBLL employeeBLL)
        {
            _employeeBLL = employeeBLL;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var list = await _employeeBLL.GetAllEmployeesAsync();
            return Ok(list);
        }

        [HttpGet("department/{id}")]
        public async Task<IActionResult> GetByDepartment(int id)
        {
            var employees = await _employeeBLL.GetEmployeesByDepartmentAsync(id);
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _employeeBLL.GetEmployeeByIdAsync(id);
            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int newId = await _employeeBLL.AddNewEmployeeAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = newId }, new { EmployeeID = newId });
        }

        [HttpGet("projects")]
        public async Task<IActionResult> GetProjectSummary()
        {
            var summary = await _employeeBLL.GetEmployeeProjectSummaryAsync();
            return Ok(summary);
        }

        [HttpGet("filter")]
        public async Task<IActionResult> Filter([FromQuery] EmployeeFilterParams filter)
        {
            var result = await _employeeBLL.FilterEmployeesAsync(filter);
            return Ok(result);
        }
    }
}