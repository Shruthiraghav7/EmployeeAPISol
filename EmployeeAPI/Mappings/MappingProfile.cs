using AutoMapper;
using EmployeeAPI.DTO;
using EmployeeAPI.Migrations;
using EmployeeAPI.Model;

namespace EmployeeAPI.Mappings
{
    public class MappingProfile:Profile
    {
        public MappingProfile() {
            CreateMap<Employee, EmployeeDTO>().ReverseMap();
            CreateMap<Employee, CreateEmployeeDTO>().ReverseMap();
            CreateMap<Department, DepartmentDTO>().ReverseMap();
            CreateMap<Department, CreateDepartmentDTO>().ReverseMap();
            CreateMap<UpdateEmployeeDTO, Employee>().ReverseMap();
            CreateMap<DeptDropDownDTO, Department>().ReverseMap();
        }

    }
}
