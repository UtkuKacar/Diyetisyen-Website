using Dietitian.Application.Interfaces;
using Dietitian.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Dietitian.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInMemoryInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IDietitianProfileRepository, InMemoryProfileRepository>();
        services.AddSingleton<IServiceRepository, InMemoryServiceRepository>();
        services.AddSingleton<IBlogRepository, InMemoryBlogRepository>();
        services.AddSingleton<IAppointmentRepository, InMemoryAppointmentRepository>();
        services.AddSingleton<IContactRepository, InMemoryContactRepository>();
        return services;
    }
}
