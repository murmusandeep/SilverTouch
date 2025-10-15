using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Shared.DataTransferObject;
using SilverTouchBLL.Interfaces;
using SilverTouchDAL.Interfaces;

namespace SilverTouchBLL
{
    public class DepartmentBLL : IDepartmentBLL
    {
        private readonly IDepartmentDAL _departmentDAL;
        private readonly IMapper _mapper;

        public DepartmentBLL(IDepartmentDAL departmentDAL, IMapper mapper)
        {
            _departmentDAL = departmentDAL;
            _mapper = mapper;
        }

        public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
        {
            var query = _departmentDAL.GetDepartmentsAsync();

            var result = await query
                .ProjectTo<DepartmentDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return result;
        }
    }
}
