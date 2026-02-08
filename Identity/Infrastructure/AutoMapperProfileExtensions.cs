using Identity.Application.Profiles;
using Identity.Infrastructure.Profiles;

namespace Identity.Infrastructure
{
    public static class AutoMapperProfileExtensions
    {
        public static void AddAutoMapperProfiles(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<ServicesMappingProfile>();
                cfg.AddProfile<EntityMappingProfile>();
            }, typeof(ServiceCollectionExtensions).Assembly);

        }
    }
}
