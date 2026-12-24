using MadWorldEU.Tenshu.Emails;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MadWorldEU.Tenshu;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the <see cref="TenshuDbContext"/> on PostgreSQL, using the <c>tenshu-db</c> connection string, and the repositories.</summary>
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