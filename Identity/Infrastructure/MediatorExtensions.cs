using Identity.Application.Handlers;

namespace Identity.Infrastructure
{
    public static class MediatorExtensions
    {
        public static void AddMediatRHandlers(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(UserAuthenticateHandler).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(UserRegisterHandler).Assembly);
            });
        }
    }
}
