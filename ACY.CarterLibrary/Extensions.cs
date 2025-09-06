using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ACY.CarterLibrary;

public static class Extensions
{
    public static void AddCarter(this IServiceCollection services)
    {
        var asembly=Assembly.GetCallingAssembly();
        var modules=asembly.GetTypes().Where(p=>p.IsClass && !p.IsAbstract && typeof(ICarterModule).IsAssignableFrom(p));
        foreach(var module in modules)
        {
            services.AddTransient(typeof(ICarterModule),module);
        }

    }
    public static  void MapCarter(this IEndpointRouteBuilder builder)
    {
        var modules=builder.ServiceProvider.GetServices<ICarterModule>();
        foreach(var module in modules)
        {
            module.AddRoutes(builder);
        }
    }

}