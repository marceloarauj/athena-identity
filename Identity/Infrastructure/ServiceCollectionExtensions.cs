using Identity.Application.Applications;
using Identity.Application.Interfaces;
using Identity.Infrastructure.IdentityProvider;
using Identity.Infrastructure.Options;
using Microsoft.Extensions.DependencyInjection;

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
            if(Configuration == null) 
                throw new NullReferenceException("Configuration is null");

            services.Configure<KeyCloakOptions>(Configuration.GetSection("KeyCloak"));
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
