using System.Reflection;
using APPLICATION;
using Microsoft.Extensions.DependencyInjection;

namespace Services.Application;

public static class Dependencies
{
    public static IServiceCollection RegisterApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.RegisterGenericHandlers = true;
            cfg.MaxTypesClosing = 100;
        });
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        services.AddSingleton(typeof(IRepository<>), typeof(Repository<>));

        return services;
    }
}
