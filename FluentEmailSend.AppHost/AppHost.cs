
using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var smtp4Dev = builder.AddContainer(
        "smtp4dev",
        "rnwood/smtp4dev")
  .WithEndpoint(name: "smtp",
    scheme: "tcp",
    port: 2525,
    targetPort: 25,
    isProxied: false)
  .WithHttpEndpoint(
     name: "web",
     port: 5000,
     targetPort: 80);

//Mail API
var mailApi = builder.AddProject<FluentEmailSend_API>("mail-api")
    .WithEnvironment("Smtp__Host", "localhost")
    .WithEnvironment("Smtp__Port", "2525")
    .WaitFor(smtp4Dev);

builder.Build().Run();
