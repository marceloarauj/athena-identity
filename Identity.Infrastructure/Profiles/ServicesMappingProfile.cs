using AutoMapper;
using Identity.Application.Dto.Output;
using Identity.Infrastructure.Integrations.IdentityProvider.Output;

namespace Identity.Infrastructure.Profiles
{
    public class ServicesMappingProfile : Profile
    {
        public ServicesMappingProfile()
        {
            CreateMap<LoginResponseDto, LoginResponse>();
            CreateMap<LoginResponse, LoginResponseDto>();
        }
    }
}