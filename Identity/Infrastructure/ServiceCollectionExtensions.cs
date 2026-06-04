using AthenaUnionLibrary.Authorization;
using Identity.Application.Handlers;
using Identity.Application.Interfaces.Repositories;
using Identity.Application.Interfaces.Services;
using Identity.Application.Options;
using Identity.Infrastructure.Integrations.IdentityProvider;
using Identity.Infrastructure.Options;
using Identity.Infrastructure.Repositories;
using Identity.Infrastructure.Services;
using Mediator.Mediator;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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
                services.AddMediator(cfg => cfg.RegisterServicesFromAssembly(typeof(UserAuthenticateHandler).Assembly));
                services.AddTransient<KeyCloakDelegatingHandler>();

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
            
            public void AddHttpClientServices()
            {
                services.AddHttpClient<IIdentityProvider, KeyCloakService>()
                    .AddHttpMessageHandler<KeyCloakDelegatingHandler>();
            }

            public void AddJwtAuthentication()
            {
                if (Configuration == null)
                    throw new NullReferenceException("Configuration is null");

                var identityOptions = Configuration.GetSection("Identity").Get<IdentityOptions>()
                    ?? throw new InvalidOperationException("Identity configuration section is missing");

                var key = Encoding.ASCII.GetBytes(identityOptions.Key);

                services.AddAuthorization();
                services.AddAthenaAuthorization();

                services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                    .AddJwtBearer(options =>
                    {
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = new SymmetricSecurityKey(key),
                            ValidateIssuer = true,
                            ValidIssuer = identityOptions.Issuer,
                            ValidateAudience = true,
                            ValidAudience = identityOptions.Audience,
                            ValidateLifetime = true,
                            ClockSkew = TimeSpan.Zero
                        };
                    });
            }
        }
    }
}
