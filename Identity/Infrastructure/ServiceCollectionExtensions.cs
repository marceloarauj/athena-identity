using Identity.Application.Handlers;
using Identity.Application.Interfaces.Repositories;
using Identity.Application.Interfaces.Services;
using Identity.Application.Options;
using Identity.Infrastructure.Integrations.IdentityProvider;
using Identity.Infrastructure.Options;
using Identity.Infrastructure.Repositories;
using Identity.Infrastructure.Services;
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

        extension(IServiceCollection services)
        {
            public void AddServiceOptions()
            {
                if (Configuration == null)
                    throw new NullReferenceException("Configuration is null");

                services.Configure<KeyCloakOptions>(Configuration.GetSection("KeyCloak"));
                services.Configure<IdentityOptions>(Configuration.GetSection("Identity"));
            }

            public void AddServices()
            {
                if (Configuration == null)
                    throw new NullReferenceException("Configuration is null");

                services.AddHttpClient();
                services.AddMediatRHandlers();

                services.AddDbContext<AppDbContext>(options =>
                    options.UseNpgsql(Configuration.GetConnectionString("postgresql")));

                services.AddTransient<IPermissionService, PermissionService>();

                services.AddTransient<IUnitOfWork, UnitOfWork>();
                services.AddTransient<IUserRepository, UserRepository>();
                services.AddTransient<IUserPermissionRepository, UserPermissionRepository>();
                services.AddTransient<IRoleRepository, RoleRepository>();
                services.AddTransient<IRolePermissionRepository, RolePermissionRepository>();
                services.AddTransient<IPermissionRepository, PermissionRepository>();
            }

            public void AddMediatorHandlers()
            {
                services.AddTransient<CreateRoleHandler>();
                services.AddTransient<UserAuthenticateHandler>();
                services.AddTransient<UserRegisterHandler>();
                services.AddTransient<KeyCloakDelegatingHandler>();
            }
            
            public void AddHttpClientServices()
            {
                services.AddHttpClient<IIdentityProvider, KeyCloakService>()
                    .AddHttpMessageHandler<KeyCloakDelegatingHandler>();
            }
        }
    }
}
