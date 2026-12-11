// Agme.Infrastructure/DependencyInjection.cs
using Agme.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Agme.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {

        string connectionString = configuration.GetConnectionString("AgmeDbContext") ?? throw new InvalidOperationException("Connection string 'AgmeDbContext' is not found.");
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 46));

        services.AddDbContext<AgmeDbContext>(options =>
            options.UseMySql(
                connectionString,
                serverVersion,
                mysql => mysql.EnableRetryOnFailure()) 
                );  

        return services;
    }
}