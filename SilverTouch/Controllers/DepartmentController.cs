using Microsoft.AspNetCore.Mvc;
using SilverTouchBLL.Interfaces;

namespace SilverTouch.Controllers
{
    public class DepartmentController : BaseApiController
    {
        private readonly IDepartmentBLL _departmentBLL;

        public DepartmentController(IDepartmentBLL departmentBLL)
        {
            _departmentBLL = departmentBLL;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartment()
        {
            var list = await _departmentBLL.GetAllDepartmentsAsync();
            return Ok(list);
        }
    }
}
