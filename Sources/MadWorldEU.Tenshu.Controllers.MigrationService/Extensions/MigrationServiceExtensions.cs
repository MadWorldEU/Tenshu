namespace MadWorldEU.Tenshu.Extensions;

/// <summary>Registers the services of the migration service.</summary>
internal static class MigrationServiceExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the database and the hosted service that migrates the database.</summary>
        /// <param name="configuration">The configuration that holds the <c>tenshu-db</c> connection string.</param>
        internal void AddMigrationService(IConfiguration configuration)
        {
            services.AddPostgresql(configuration);
            services.AddHostedService<DatabaseMigrator>();
        }
    }
}
