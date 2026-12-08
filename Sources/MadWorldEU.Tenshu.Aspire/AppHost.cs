var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("Api",  "../MadWorldEU.Tenshu.Controllers.Api");

builder.AddDotnetProject("Portal", "../MadWorldEU.Tenshu.Controllers.Portal");

builder.Build().Run();