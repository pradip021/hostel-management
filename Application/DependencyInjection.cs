using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using MediatR;

namespace HostelManagementSystem.Application;


public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register AutoMapper profiles from this assembly
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

      // Register MediatR handlers from this assembly
         
        // services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddMediatR(Assembly.GetExecutingAssembly());


        return services;
    }
}