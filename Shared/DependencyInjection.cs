using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Interfaces;
using Shared.Services;

namespace Shared;

public static class DependencyInjection
{
    public static IServiceCollection AddSharedLibrary(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IConfigSettingService, ConfigSettingService>();
        services.AddScoped<IStreamRequestService, StreamRequestService>();
        services.AddTransient<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IDefinitionService, DefinitionService>();
        services.AddScoped<IMailService, MailService>();
        services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
        services.AddHostedService<QueuedHostedService>();

        return services;
    }
}
