using AutoMapper;
using Identity.Application.Dto.Output;
using Identity.Infrastructure.IdentityProvider.Output;

namespace Identity.Infrastructure
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<LoginResponseDto, LoginResponse>();
            CreateMap<LoginResponse, LoginResponseDto>();
        }
    }
}