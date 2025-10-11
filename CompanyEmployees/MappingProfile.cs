using AutoMapper;
using Entities.Models;
using Shared.DataTransferObjects;

namespace CompanyEmployees;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Company, CompanyDto>()
            .ForMember(c => c.FullAddress,
                opt
                    => opt.MapFrom(x => $"{x.Address} {x.Country}")).ReverseMap();

        CreateMap<Employee, EmployeeDto>().ReverseMap();
        CreateMap<CompanyForCreationDto, Company>().ReverseMap();
        CreateMap<EmployeeForCreationDto, Employee>().ReverseMap();

        CreateMap<EmployeeForUpdateDto, Employee>().ReverseMap();
        CreateMap<CompanyForUpdateDto, Company>().ReverseMap();
        CreateMap<User, UserForRegistrationDto>().ReverseMap();
    }
}