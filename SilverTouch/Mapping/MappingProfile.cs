using AutoMapper;
using Shared.DataTransferObject;
using SilverTouchDAL.Models;

namespace SilverTouch.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<VwEmployeeDetail, EmployeeDetailDto>().ReverseMap();
            CreateMap<Employee, EmployeeDetailDto>().ReverseMap();
            CreateMap<CreateEmployeeDto, Employee>().ForMember(dest => dest.DateOfJoining, opt => opt.Ignore());
            CreateMap<EmployeeProjectSummaryDto, EmployeeProjectSummaryView>().ReverseMap();
            CreateMap<Department, DepartmentDto>().ReverseMap();
            CreateMap<Employee, EmployeeDto>().ReverseMap();
        }
    }
}
