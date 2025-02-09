using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Persistence.Services;

namespace OpenRealtor.Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPMSettingPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            var CurrentDatabase = configuration.GetConnectionString("CurrentDatabase");

            var connectionString = configuration.GetConnectionString(CurrentDatabase);

            if (CurrentDatabase == "PostgreSQLDatabase")
            {
                services.AddDbContext<OpenRealtorContext>(options =>

             options.UseNpgsql(connectionString,
                             x =>
                             {
                                 x.MigrationsHistoryTable("__MigrationsHistory");
                             }));
                services.AddTransient<IOpenRealtorContext>(provider => provider.GetService<OpenRealtorContext>());
            }
            else if (CurrentDatabase == "OracleDatabase")
            {
                services.AddDbContext<OpenRealtorContext>(options =>

                options.UseOracle(connectionString,
                               x =>
                               {
                                   x.MigrationsHistoryTable("__MigrationsHistory");
                               }));

                services.AddTransient<IOpenRealtorContext>(provider => provider.GetService<OpenRealtorContext>());
            }
            else if (CurrentDatabase == "MSSQLDatabase")
            {
                services.AddDbContext<OpenRealtorContext>(options =>

                options.UseSqlServer(connectionString,
                       x =>
                       {
                           x.MigrationsHistoryTable("__MigrationsHistory");
                       }));

                services.AddTransient<IOpenRealtorContext>(provider => provider.GetService<OpenRealtorContext>());
            }

            return services;
        }
    }
}
