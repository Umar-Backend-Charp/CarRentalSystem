using AutoMapper;
using Domain.DTOs.Car;
using Domain.DTOs.Rental;
using Domain.DTOs.User;
using Domain.Entities;

namespace Infrastructure.Profiles;

public class ApplicationProfile : Profile 
{
    public ApplicationProfile()
    {
        // User maps
        CreateMap<RegisterDto, User>();
        CreateMap<UpdateUserDto, User>()
            .ForAllMembers(opts => opts.Condition(
            (src, dest, srcMember) => srcMember != null
        ));
        CreateMap<User, GetUserDto>();
        
        // Car maps
        CreateMap<CreateCarDto, Car>();
        CreateMap<UpdateCarDto, Car>().ForAllMembers(opts =>
            opts.Condition((src, dest, srcMember) => srcMember != null));
        CreateMap<Car, GetCarDto>();
        
        // Rental maps
        CreateMap<CreateRentalDto, Rental>();
        CreateMap<UpdateRentalDto, Rental>().ForAllMembers(opts =>
            opts.Condition((src, dest, srcMember) => srcMember != null));
        CreateMap<Rental, GetRentalDto>();
    }
}