using System.Text.Json;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin();

var tenshuDb = postgres.AddDatabase("tenshu-db");

var api = builder.AddDotnetProject("Api", "../MadWorldEU.Tenshu.Controllers.Api")
    .WithHttpEndpoint(8000)
    .WithHttpsEndpoint(8001)
    .WithReference(tenshuDb)
    .WaitFor(tenshuDb);

// Applies the EF Core migrations and exits; the API only starts after it finished successfully.
// Shown as a child of the API in the Aspire dashboard.
var migrations = builder.AddDotnetProject("MigrationService", "../MadWorldEU.Tenshu.Controllers.MigrationService")
    .WithReference(tenshuDb)
    .WaitFor(tenshuDb)
    .WithParentRelationship(api);

api.WaitForCompletion(migrations);

builder.AddDotnetProject("Portal", "../MadWorldEU.Tenshu.Controllers.Portal")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();

builder.Build().Run();