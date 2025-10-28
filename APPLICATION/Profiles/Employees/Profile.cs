using APPLICATION.Models.Employees;
using AutoMapper;

namespace APPLICATION.Profiles.Employees;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee, EmployeeModel>().ReverseMap();
    }
}
