using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenRealtor.Domain.Helpers;
using System;
using System.IO;

namespace OpenRealtor.Persistence.Services;

public abstract class DesignTimeDbContextFactoryBase<TContext> : IDesignTimeDbContextFactory<TContext> where TContext : DbContext
{
    private string CurrentDatabase = "";
    private const string asp_environment = "ASPNETCORE_ENVIRONMENT";

    public TContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory() + string.Format("{0}..{0}OpenRealtor.API", Path.DirectorySeparatorChar);
       
        return Create(basePath,  Environment.GetEnvironmentVariable(asp_environment));
    }

    protected abstract TContext CreateNewInstance(DbContextOptions<TContext> options);


    private TContext Create(string basePath, string environment)
    {

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json")
              .AddJsonFile($"appsettings.{environment}.json", true, true)
            .AddEnvironmentVariables()
            .Build();

        CurrentDatabase = configuration.GetConnectionString("CurrentDatabase");
        var helperService = new HelperService();
        var connectionString = configuration.GetConnectionString(CurrentDatabase);


        return Create(connectionString);
    }

    private TContext Create(string connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentException($"Connection string '{CurrentDatabase}' is null or empty.", nameof(connectionString));
        }

        Console.WriteLine($"DesignTimeDbContextFactoryBase.Create(string): Connection string: '{connectionString}'.");

        var optionsBuilder = new DbContextOptionsBuilder<TContext>();

        if (CurrentDatabase == "PostgreSQLDatabase")
        {
            optionsBuilder.UseNpgsql(connectionString,
              x =>
              {
                  x.MigrationsHistoryTable("__MigrationsHistory");
              });
        }
        else if (CurrentDatabase == "OracleDatabase")
        {
            optionsBuilder.UseOracle(connectionString,
                          x =>
                          {
                              x.MigrationsHistoryTable("__MigrationsHistory");
                          });
        }
        else if (CurrentDatabase == "MSSQLDatabase")
        {
            optionsBuilder.UseSqlServer(connectionString,
                          x =>
                          {
                              x.MigrationsHistoryTable("__MigrationsHistory");
                          });
        }

        return CreateNewInstance(optionsBuilder.Options);
    }
}
