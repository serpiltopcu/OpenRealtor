using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Interfaces;
using Shared.Services;

namespace Shared;

public static class DependencyInjection
{
    public static IServiceCollection AddSharedLibrary(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IConfigSettingService, ConfigSettingService>();
        services.AddTransient<IStreamRequestService, StreamRequestService>();
        services.AddTransient<ICurrentUserService, CurrentUserService>();
        services.AddTransient<IDefinitionService, DefinitionService>();
        return services;
    }
}
