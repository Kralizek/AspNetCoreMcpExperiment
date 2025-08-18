var builder = DistributedApplication.CreateBuilder(args);

var idp = builder.AddProject<Projects.IdentityServer>("idp");

EndpointReference apiEndpoint = null!;

var api = builder.AddProject<Projects.API>("api")
    .WithReference(idp)
    .WithEnvironment("Service__Address", () => apiEndpoint.Url)
    .WithEnvironment("Authentication__Authority", idp.GetEndpoint("https"))
    .WithEnvironment("Authentication__ClientId", "mcp")
    .WithEnvironment("Authentication__ClientSecret", "secret");

apiEndpoint = api.GetEndpoint("https");

builder.Build().Run();
