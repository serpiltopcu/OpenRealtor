using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Persistence.Services;

namespace OpenRealtor.Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddOpenRealtorPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            var currentDatabase = configuration.GetConnectionString("CurrentDatabase");
            var connectionString = configuration.GetConnectionString(currentDatabase);

            if (currentDatabase == "PostgreSQLDatabase")
            {
                services.AddDbContext<OpenRealtorContext>(options =>
                    options.UseNpgsql(connectionString, x =>
                    {
                        x.MigrationsHistoryTable("__MigrationsHistory");
                    }));
            }
            else if (currentDatabase == "OracleDatabase")
            {
                services.AddDbContext<OpenRealtorContext>(options =>
                    options.UseOracle(connectionString, x =>
                    {
                        x.MigrationsHistoryTable("__MigrationsHistory");
                    }));
            }
            else if (currentDatabase == "MSSQLDatabase")
            {
                services.AddDbContext<OpenRealtorContext>(options =>
                    options.UseSqlServer(connectionString, x =>
                    {
                        x.MigrationsHistoryTable("__MigrationsHistory");
                    }));
            }

            // Tüm veritabanı türleri için geçerli bağlama
            services.AddScoped<IOpenRealtorContext, OpenRealtorContext>();

            return services;
        }
    }

}
