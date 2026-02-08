using AutoMapper;
using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;
using Identity.Domain.Entities;

namespace Identity.Application.Profiles
{
    public class EntityMappingProfile : Profile
    {
        public EntityMappingProfile()
        {
            CreateMap<UserRegisterDto, UserEntity>();
            CreateMap<UserPermissionEntity, UserPermissionResponseDto>().ForMember(
                dest => dest.Code,
                opt => opt.MapFrom(src => src.Permission != null ? src.Permission.Code : null)
            ).ForMember(
                dest => dest.Description,
                opt => opt.MapFrom(src => src.Permission != null ? src.Permission.Description : null)
            );
        }
    }
}
