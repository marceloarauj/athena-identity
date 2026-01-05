using AutoMapper;
using Identity.Application.Dto.Output;
using Identity.Domain.Entities;
using Identity.Infrastructure.IdentityProvider.Output;

namespace Identity.Infrastructure
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<LoginResponseDto, LoginResponse>();
            CreateMap<LoginResponse, LoginResponseDto>();

            CreateMap<UserPermissionEntity, UserPermissionResponseDto>().ForMember(
                dest => dest.Code,
                opt => opt.MapFrom(src => src.Permission.Code)
            ).ForMember(
                dest => dest.Description,
                opt => opt.MapFrom(src => src.Permission.Description)
            );
        }
    }
}