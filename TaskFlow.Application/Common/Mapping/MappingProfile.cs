using AutoMapper;
using TaskFlow.Application.Users.DTOs;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Common.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));

            //CreateMap<CreateUserDto, User>()
            //    .ForMember
        }
    }
}
