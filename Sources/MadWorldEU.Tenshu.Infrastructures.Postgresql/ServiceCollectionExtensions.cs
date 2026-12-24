using MadWorldEU.Tenshu.Emails;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MadWorldEU.Tenshu;

/// <summary>Registers the PostgreSQL infrastructure in the dependency injection container.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the <see cref="TenshuDbContext"/> on PostgreSQL, using the <c>tenshu-db</c> connection string, and the repositories.</summary>
        /// <param name="configuration">The configuration that holds the <c>tenshu-db</c> connection string.</param>
        public void AddPostgresql(IConfiguration configuration)
        {
            services.AddDbContext<TenshuDbContext>(options => 
                options.UseNpgsql(configuration.GetConnectionString("tenshu-db"), 
                    builder =>
                    {
                        builder.MigrationsAssembly("Postgresql");
                        builder.UseNodaTime();
                    })
                    .UseSnakeCaseNamingConvention());

            services.AddScoped<IEmailRepository, EmailRepository>();
        }
    }
}