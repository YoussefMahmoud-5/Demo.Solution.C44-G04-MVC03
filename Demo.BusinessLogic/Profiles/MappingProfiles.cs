using AutoMapper;
using Demo.BusinessLogic.DataTrasferObjects.Employee;
using Demo.DataAccess.Models.EmployeeModule;
using Demo.DataAccess.Models.Shared;

namespace Demo.BusinessLogic.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Employee, EmployeeDto>()
                 .ForMember(dist => dist.EmpGender, option => option.MapFrom(scr => scr.Gender))
                 .ForMember(dist => dist.EmpType, option => option.MapFrom(scr => scr.EmployeeType))
                 .ForMember(dist => dist.DepartmentName, option => option.MapFrom(scr => scr.Department == null ? "No Department" : scr.Department.Name));

            CreateMap<Employee, EmployeeDeitalsDto>()
                  .ForMember(dist => dist.Gender, option => option.MapFrom(scr => scr.Gender))
                  .ForMember(dist => dist.EmployeeType, option => option.MapFrom(scr => scr.EmployeeType))
                  .ForMember(dist => dist.HiringDate, option => option.MapFrom(scr => DateOnly.FromDateTime(scr.HiringDate)))
                 .ForMember(dist => dist.DepartmentName, option => option.MapFrom(scr => scr.Department == null ? "No Department" : scr.Department.Name))
                 .ForMember(dist => dist.Image , option => option.MapFrom(scr => scr.Image));

            CreateMap<CreatedEmployeeDto,Employee>()
                  .ForMember(dist => dist.HiringDate , option => option.MapFrom(scr => scr.HiringDate.ToDateTime(new TimeOnly()))); 
            CreateMap<UpdatedEmployeeDto,Employee>()
                  .ForMember(dist => dist.HiringDate , option => option.MapFrom(scr => scr.HiringDate.ToDateTime(new TimeOnly())));
        }
    }
}
