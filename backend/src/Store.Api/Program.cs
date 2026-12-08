using Store.Api.Extensions;
using Store.Application;
using Store.Infrastructure;
using Store.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddWebApi(builder.Configuration);

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();
app.UseWebApi();
await app.RunAsync();

/// <summary>Entry point. Declared partial so integration tests can reference it.</summary>
public partial class Program;
