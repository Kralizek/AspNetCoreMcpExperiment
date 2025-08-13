var builder = DistributedApplication.CreateBuilder(args);

var idp = builder.AddProject<Projects.IdentityServer>("idp");

var api = builder.AddProject<Projects.API>("api");

builder.Build().Run();
