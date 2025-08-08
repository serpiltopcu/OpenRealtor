using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OpenRealtor.Application.Common.Behaviours;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Common.Services;
using Shared;
using OpenRealtor.Persistence;
namespace OpenRealtor.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOpenRealtorApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IOfferService, OfferService>();
        services.AddScoped<IAdminService, AdminService>();

        services.AddSharedLibrary(configuration);
        services.AddOpenRealtorPersistence(configuration);
        return services;
    }
}
