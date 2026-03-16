var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.TechTest_Api>("techtest-api");

builder.AddProject<Projects.TechTest_Client>("techtest-client");

builder.Build().Run();
