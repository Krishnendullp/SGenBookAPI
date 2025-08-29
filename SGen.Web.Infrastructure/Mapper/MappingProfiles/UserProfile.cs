using AutoMapper;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace SGen.Web.Infrastructure.Mapper.MappingProfiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // Entity -> DTO
            CreateMap<User, UserDto>();

            // DTO -> Entity (if needed)
            CreateMap<UserDto, User>();
        }
    }
}
