using DealPipeline.Api.Data;
using DealPipeline.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace DealPipeline.Api.Api;

public sealed record MoveRequest(
    string? FromStage, string? ToStage, string? Reason, decimal? OfferAmount, string? NextStep, DateOnly? NextStepDue);

public sealed record NoteRequest(string? Text);

public sealed record NextStepRequest(string? NextStep, DateOnly? NextStepDue);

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
            // Set by Render, so a deployment can be matched to its commit from outside.
            commit = Environment.GetEnvironmentVariable("RENDER_GIT_COMMIT"),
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
            if (await CurrentUserAsync(request, db) is not { } user) return UnknownUser();

            // The query limits rows to what Access.CanView allows.
            var deals = await db.Deals.AsNoTracking()
                .Include(d => d.Property).Include(d => d.Owner)
                .Where(d => user.Role == Role.Manager || d.OwnerId == user.Id)
                .ToListAsync();

            var today = BusinessClock.Today(DateTime.UtcNow);
            return Results.Ok(AttentionRules.InMorningOrder(deals, today).Select(x => Summary(x.Deal, x.Attention)));
        });

        app.MapGet("/api/pipeline", async (HttpRequest request, AppDbContext db) =>
        {
            if (await CurrentUserAsync(request, db) is not { } user) return UnknownUser();
            if (!Access.CanViewOverview(user))
                return Results.Problem("Only the manager can see the pipeline overview.", statusCode: 403);

            var deals = await db.Deals.AsNoTracking().Include(d => d.Property).ToListAsync();
            var summary = PipelineSummary.From(deals, BusinessClock.Today(DateTime.UtcNow));

            return Results.Ok(new
            {
                Stages = summary.Stages.Select(s => new { Stage = s.Stage.ToString(), s.Count, s.Value, s.Flagged }),
                summary.OpenCount,
                summary.OpenValue,
                summary.OpenFlagged,
            });
        });

        app.MapGet("/api/deals/{id:int}", async (int id, HttpRequest request, AppDbContext db) =>
        {
            if (await CurrentUserAsync(request, db) is not { } user) return UnknownUser();
            if (await FindDealAsync(db, id) is not { } deal || !Access.CanView(user, deal)) return NoSuchDeal();
            return Results.Ok(await DetailAsync(db, user, deal));
        });

        app.MapPost("/api/deals/{id:int}/moves", (int id, MoveRequest body, HttpRequest request, AppDbContext db) =>
            ChangeAsync(id, request, db, (deal, user, now) =>
            {
                if (ParseStage(body.FromStage) is not { } from || ParseStage(body.ToStage) is not { } to)
                    return Invalid("Send a known fromStage and toStage.");
                if (from != deal.Stage) return Conflict();

                var move = new MoveCommand(from, to, body.Reason, body.OfferAmount, body.NextStep, body.NextStepDue);
                return Workflow.Move(deal, move, user.Id, now) is { } error ? Invalid(error) : null;
            }));

        app.MapPost("/api/deals/{id:int}/notes", (int id, NoteRequest body, HttpRequest request, AppDbContext db) =>
            ChangeAsync(id, request, db, (deal, user, now) =>
                Workflow.AddNote(deal, body.Text, user.Id, now) is { } error ? Invalid(error) : null));

        app.MapPut("/api/deals/{id:int}/next-step", (int id, NextStepRequest body, HttpRequest request, AppDbContext db) =>
            ChangeAsync(id, request, db, (deal, user, now) =>
                Workflow.SetNextStep(deal, body.NextStep, body.NextStepDue, user.Id, now) is { } error ? Invalid(error) : null));

        // Unknown API routes must not fall through to the single-page app.
        app.MapFallback("/api/{**path}", () => Results.NotFound());
    }

    /// <summary>Shared by every write: identify, authorize, apply the rule, save the deal and its history together.</summary>
    private static async Task<IResult> ChangeAsync(
        int id, HttpRequest request, AppDbContext db, Func<Deal, Agent, DateTime, IResult?> apply)
    {
        if (await CurrentUserAsync(request, db) is not { } user) return UnknownUser();
        if (await FindDealAsync(db, id) is not { } deal || !Access.CanView(user, deal)) return NoSuchDeal();
        if (!Access.CanEdit(user, deal))
            return Results.Problem("Only the agent who owns this deal can change it.", statusCode: 403);

        if (apply(deal, user, DateTime.UtcNow) is { } refusal) return refusal;

        try
        {
            await db.SaveChangesAsync(); // one transaction
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict();
        }

        return Results.Ok(await DetailAsync(db, user, deal));
    }

    private static async Task<Agent?> CurrentUserAsync(HttpRequest request, AppDbContext db) =>
        int.TryParse(request.Headers[DemoUserHeader], out var userId) ? await db.Agents.FindAsync(userId) : null;

    private static Task<Deal?> FindDealAsync(AppDbContext db, int id) =>
        db.Deals.Include(d => d.Property).Include(d => d.Owner).SingleOrDefaultAsync(d => d.Id == id);

    private static DealStage? ParseStage(string? name) =>
        Enum.GetValues<DealStage>().Cast<DealStage?>().FirstOrDefault(s => s.ToString() == name);

    private static IResult UnknownUser() =>
        Results.Problem($"Send a known demo user id in {DemoUserHeader}.", statusCode: 400);

    private static IResult NoSuchDeal() => Results.Problem("Deal not found.", statusCode: 404);

    private static IResult Invalid(string message) => Results.Problem(message, statusCode: 400);

    private static IResult Conflict() =>
        Results.Problem("This deal changed since you opened it. Check the latest version and try again.", statusCode: 409);

    private static object Summary(Deal d, Attention attention) => new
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
        Attention = new { Level = attention.Level.ToString(), attention.Rank, attention.Reasons },
    };

    private static async Task<object> DetailAsync(AppDbContext db, Agent user, Deal deal)
    {
        var today = BusinessClock.Today(DateTime.UtcNow);
        var history = await db.Activities.AsNoTracking()
            .Where(a => a.DealId == deal.Id)
            .Join(db.Agents, a => a.ActorId, agent => agent.Id, (a, agent) => new { Activity = a, Actor = agent.Name })
            .OrderByDescending(x => x.Activity.At).ThenByDescending(x => x.Activity.Id)
            .ToListAsync();
        var canEdit = Access.CanEdit(user, deal);

        return new
        {
            Deal = Summary(deal, AttentionRules.For(deal, today)),
            Today = today,
            CanEdit = canEdit,
            // The server says which moves exist and what each needs, so the client holds no copy of the rules.
            Moves = (canEdit ? Workflow.AllowedMoves(deal.Stage) : []).Select(to => new
            {
                To = to.ToString(),
                NeedsReason = Workflow.RequiresReason(deal.Stage, to),
                NeedsOffer = Workflow.RequiresOfferAmount(deal, to),
                TakesOffer = to == DealStage.OfferMade,
                NeedsNextStep = Workflow.IsOpen(to),
            }),
            deal.OfferAmount,
            Property = new
            {
                deal.Property.PropertyType,
                deal.Property.Beds,
                deal.Property.Baths,
                deal.Property.Sqft,
                deal.Property.YearBuilt,
                deal.Property.ListPrice,
                deal.Property.ArvEstimate,
                deal.Property.RepairEstimate,
            },
            History = history.Select(x => new
            {
                x.Activity.Id,
                Type = x.Activity.Type.ToString(),
                x.Activity.Text,
                x.Actor,
                x.Activity.At,
            }),
        };
    }
}
