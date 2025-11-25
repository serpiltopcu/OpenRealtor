using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OpenRealtor.Application.Common.Behaviours;
using OpenRealtor.Application.Common.Dto.OfferMail;
using OpenRealtor.Application.Common.Dto.OfferMail.Rules;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Common.Services;
using OpenRealtor.Application.Common.Services.OfferEmail;
using OpenRealtor.Persistence;
using Shared;
using System.Reflection;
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
    //    services.AddScoped<IOfferEmailRule, AdminService>();

        services.AddSharedLibrary(configuration);
        services.AddOpenRealtorPersistence(configuration);

        // idempotency için deduper
        services.AddScoped<IOfferEmailDeduper, OfferEmailDeduper>();

        // context builder
        services.AddSingleton<OfferEmailContextBuilder>();

        // rule engine
        services.AddSingleton<OfferEmailRuleEngine>();

        // background service
      //  services.AddHostedService<OfferEmailBackgroundService>();
        return services;
    }
}
