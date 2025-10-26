using Identity.Application.Applications;
using Identity.Application.Interfaces;
using Identity.Application.Options;
using Identity.Infrastructure.IdentityProvider;
using Identity.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        private static ConfigurationManager? Configuration { get; set; }

        public static void SetConfiguration(ConfigurationManager configuration)
        {
            Configuration ??= configuration;
        }

        public static void AddServiceOptions(this IServiceCollection services)
        {
            if (Configuration == null)
                throw new NullReferenceException("Configuration is null");

            services.Configure<KeyCloakOptions>(Configuration.GetSection("KeyCloak"));
            services.Configure<IdentityOptions>(Configuration.GetSection("Identity"));
        }

        public static void AddServices(this IServiceCollection services) 
        {
            if (Configuration == null)
                throw new NullReferenceException("Configuration is null");
            
            services.AddHttpClient();
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            }, typeof(ServiceCollectionExtensions).Assembly);

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(Configuration.GetConnectionString("postgresql")));

            services.AddTransient<AuthenticationApplication>();
            services.AddTransient<KeyCloakDelegatingHandler>();
        }

        public static void AddHttpClientServices(this IServiceCollection services)
        {   
            services.AddHttpClient<IIdentityProvider, KeyCloakService>()
                .AddHttpMessageHandler<KeyCloakDelegatingHandler>();
        }
    }
}
