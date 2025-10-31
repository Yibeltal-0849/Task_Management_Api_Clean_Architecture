using AutoMapper;
using Task_Management.Domain.Entities;
using Task_Management.Application.DTOs;

namespace Task_Management.Application.MappingProfiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>();
        }
    }
}
