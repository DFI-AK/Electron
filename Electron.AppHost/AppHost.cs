var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache")
    .WithLifetime(ContainerLifetime.Session)
    .WithDataVolume("volume");

var postgres = builder.AddPostgres("postgres")
    .WithHostPort(port: 55342)
    .WithDataVolume("volume")
    .WithReference(cache)
    .WithLifetime(ContainerLifetime.Persistent)
    .WaitFor(cache);

var identityDb = postgres.AddDatabase("electronAuthDb");

var authApi = builder.AddProject<Projects.Electron_Auth>("electron-auth")
    .WithReference(identityDb)
    .WaitFor(identityDb);

builder.AddNpmApp("Electron-ClientApp", "../Electron.ClientApp")
    .WithHttpEndpoint(env: "PORT", port: 4200)
    .WithReference(authApi)
    .WaitFor(authApi);

builder.Build().Run();
