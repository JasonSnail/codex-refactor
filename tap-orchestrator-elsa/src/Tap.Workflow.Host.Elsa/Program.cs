using Tap.Elsa.Workflows.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTapElsaWorkflows();

var app = builder.Build();

app.MapGet("/", () => "Tap Elsa Host online. Dashboard wiring pending.");

app.Run();
