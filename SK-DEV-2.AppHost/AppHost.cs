var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.SK_DEV_2>("sk-dev-2");

builder.Build().Run();
