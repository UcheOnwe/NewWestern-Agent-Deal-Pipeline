using DealPipeline.Api.Api;
using DealPipeline.Api.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Set the ConnectionStrings__Default environment variable.");

// Password authentication only. Turning GSS off avoids a missing Kerberos library error in the container.
var database = new NpgsqlConnectionStringBuilder(connectionString) { GssEncryptionMode = GssEncryptionMode.Disable };
builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(database.ConnectionString));
builder.Services.AddProblemDetails();

// Render supplies the port to listen on.
if (Environment.GetEnvironmentVariable("PORT") is { Length: > 0 } port)
    builder.WebHost.UseSetting(WebHostDefaults.HttpPortsKey, port);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await SeedData.SeedIfEmptyAsync(db, Path.Combine(AppContext.BaseDirectory, "seed", "properties.json"), DateTime.UtcNow);
}

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapPipelineApi();
app.MapFallbackToFile("index.html");

app.Run();
