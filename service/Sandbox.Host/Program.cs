using Sandbox.Application;
using Sandbox.Host.Endpoints;
using Sandbox.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApplication().AddInfrastructure();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapTodoEndpoints();

app.Run();
