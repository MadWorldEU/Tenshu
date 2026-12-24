namespace MadWorldEU.Tenshu.Extensions;

internal static class MigrationServiceExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the database and the hosted service that migrates the database.</summary>
        internal void AddMigrationService(IConfiguration configuration)
        {
            services.AddPostgresql(configuration);
            services.AddHostedService<DatabaseMigrator>();
        }
    }
}
