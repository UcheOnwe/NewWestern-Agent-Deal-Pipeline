using DealPipeline.Api.Data;
using DealPipeline.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace DealPipeline.Api.Api;

public static class Endpoints
{
    /// <summary>Demo only: names which seeded person the caller is viewing as. It is not authentication.</summary>
    public const string DemoUserHeader = "X-Demo-User";

    public static void MapPipelineApi(this WebApplication app)
    {
        // Liveness only. Deliberately skips the database so health checks do not keep Neon awake.
        app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));

        app.MapGet("/api/status", async (AppDbContext db) => Results.Ok(new
        {
            database = "connected",
            agents = await db.Agents.CountAsync(),
            properties = await db.Properties.CountAsync(),
            deals = await db.Deals.CountAsync(),
        }));

        app.MapGet("/api/users", async (AppDbContext db) =>
            await db.Agents.OrderBy(a => a.Id)
                .Select(a => new { a.Id, a.Name, Role = a.Role.ToString() })
                .ToListAsync());

        app.MapGet("/api/deals", async (HttpRequest request, AppDbContext db) =>
        {
            if (!int.TryParse(request.Headers[DemoUserHeader], out var userId)
                || await db.Agents.FindAsync(userId) is not { } user)
                return Results.Problem($"Send a known demo user id in {DemoUserHeader}.", statusCode: 400);

            var deals = await db.Deals.AsNoTracking()
                .Include(d => d.Property).Include(d => d.Owner)
                .Where(d => user.Role == Role.Manager || d.OwnerId == user.Id)
                .OrderBy(d => d.Stage == DealStage.Closed || d.Stage == DealStage.FellThrough)
                .ThenBy(d => d.PropertyId)
                .ToListAsync();

            return Results.Ok(deals.Select(d => new
            {
                d.Id,
                d.Property.Address,
                d.Property.City,
                d.Property.State,
                Owner = d.Owner.Name,
                d.SellerName,
                Stage = d.Stage.ToString(),
                d.NextStep,
                d.NextStepDue,
                d.Value,
            }));
        });

        // Unknown API routes must not fall through to the single-page app.
        app.MapFallback("/api/{**path}", () => Results.NotFound());
    }
}
