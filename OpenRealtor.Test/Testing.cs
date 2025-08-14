using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using OpenRealtor.Application;
using OpenRealtor.Application.Common.Behaviours;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Common.Services;
using OpenRealtor.Application.Methods.Command.Users.Login;
using OpenRealtor.Persistence.Services;
using Shared;
using Shared.Dto;
using Shared.Interfaces;
using Shared.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Test
{
    public class Testing
    {
        public static IServiceProvider Provider = null!;

        public static void Init()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                          .AddJsonFile($"appsettings.json", false, true)
                          .Build();

            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddOpenRealtorApplication(configuration);

            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssemblies(
                    typeof(OpenRealtor.Application.DependencyInjection).Assembly
                )
            );

            services.AddLogging(b =>
            {
                b.AddConsole();     // isterseniz
                b.AddDebug();       // isterseniz
                                    // b.SetMinimumLevel(LogLevel.Information);
            });

            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            services.Configure<CustomTokenOption>(configuration.GetSection("TokenOption"));
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            services.AddOpenRealtorApplication(configuration);
            services.AddSingleton<ICurrentUserService, FakeCurrentUserService>();
            Provider = services.BuildServiceProvider();
        }
    }
}
