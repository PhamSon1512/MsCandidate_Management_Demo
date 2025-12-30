using Microsoft.Extensions.DependencyInjection;

namespace MsCandidate.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Đăng ký các service, handler, validator, behaviors ở đây

            // services.AddScoped<IMediator, Mediator>();
            // services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

            return services;
        }
    }
}
