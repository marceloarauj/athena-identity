using Identity.Application.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Infrastructure;
using Identity.Tests.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Moq;
using System.Text;

namespace Identity.Tests.Controllers
{
    public class RoleApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureTestServices(services =>
            {
                // Override JWT validation to use the test key — must run after AddJwtAuthentication()
                services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(TokenHelper.TestKey));
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = key,
                        ValidateIssuer = true,
                        ValidIssuer = TokenHelper.TestIssuer,
                        ValidateAudience = true,
                        ValidAudience = TokenHelper.TestAudience,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

                // Replace DbContext with in-memory to avoid needing a real PostgreSQL
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor != null) services.Remove(descriptor);
                services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("TestDb"));

                // Replace IUnitOfWork with a mock so the handler can execute
                services.RemoveAll<IUnitOfWork>();
                services.AddScoped<IUnitOfWork>(_ => BuildUnitOfWorkMock().Object);
            });
        }

        private static Mock<IUnitOfWork> BuildUnitOfWorkMock()
        {
            var mock = new Mock<IUnitOfWork>();

            var roleRepo = new Mock<IRoleRepository>();
            roleRepo.Setup(r => r.GetByName(It.IsAny<string>())).ReturnsAsync((RoleEntity?)null);
            mock.Setup(u => u.RoleRepository).Returns(roleRepo.Object);

            var permRepo = new Mock<IPermissionRepository>();
            permRepo.Setup(r => r.GetByCodesAsync(It.IsAny<List<string>>())).ReturnsAsync([]);
            mock.Setup(u => u.PermissionRepository).Returns(permRepo.Object);

            var rolePermRepo = new Mock<IRolePermissionRepository>();
            mock.Setup(u => u.RolePermissionRepository).Returns(rolePermRepo.Object);

            mock.Setup(u => u.CommitAsync()).Returns(Task.CompletedTask);

            return mock;
        }
    }
}
