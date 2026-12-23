using DealPipeline.Api.Api;
using DealPipeline.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = DatabaseConnection.Normalize(builder.Configuration.GetConnectionString("Default"));
builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(connectionString));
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
