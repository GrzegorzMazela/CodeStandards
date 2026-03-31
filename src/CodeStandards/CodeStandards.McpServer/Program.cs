var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DocumentationService>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithTools<StandardsTools>();

var app = builder.Build();
app.MapMcp();
app.UseHttpsRedirection();

await app.RunAsync();