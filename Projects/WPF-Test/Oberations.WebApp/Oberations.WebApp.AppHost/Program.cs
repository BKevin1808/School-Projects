var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.Oberations_WebApp_ApiService>("apiservice");

builder.AddProject<Projects.Oberations_WebApp_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
