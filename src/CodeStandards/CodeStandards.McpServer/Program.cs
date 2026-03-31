var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DocumentationService>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithTools<StandardsTools>();

var app = builder.Build();
app.MapMcp();

if (!builder.Configuration.GetValue("DisableHttpsRedirection", false))
    app.UseHttpsRedirection();

await app.RunAsync();