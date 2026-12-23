using System.Text.Json;
using DealPipeline.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace DealPipeline.Api.Data;

/// <summary>
/// Turns the official properties into synthetic deals. Properties come from data/properties.json;
/// agents, sellers, stages, dates and notes are invented. Dates are relative to the seeding day.
/// </summary>
public static class SeedData
{
    private const int Daniel = 1, Jordan = 2, Priya = 3;

    private sealed record Spec(
        int Owner, DealStage Stage, int DaysInStage, int DaysSinceTouch,
        int? DueIn, string? NextStep, string Note, string Seller);

    // One row per property, in file order. A null DueIn means no next step.
    private static readonly Spec[] Specs =
    [
        new(Daniel, DealStage.Lead, 3, 1, 2, "Call seller to confirm interest", "Inbound from list. Seller open to a cash offer.", "Alma Reyes"),
        new(Daniel, DealStage.Lead, 12, 9, -5, "Follow up on voicemail", "Left voicemail, no answer yet.", "Victor Huang"),
        new(Daniel, DealStage.Lead, 2, 2, null, null, "New lead, not yet contacted.", "Nadia Brooks"),
        new(Daniel, DealStage.Lead, 16, 2, 4, "Schedule walkthrough", "Seller keeps postponing the visit.", "Terrence Cole"),
        new(Daniel, DealStage.Lead, 1, 0, 0, "Intro call at 3pm", "Referral from a past seller.", "Grace Okafor"),
        new(Daniel, DealStage.Evaluating, 4, 1, 1, "Get roof estimate", "Walkthrough done. Roof needs a closer look.", "Luis Ortega"),
        new(Daniel, DealStage.Evaluating, 8, 7, -3, "Run comps", "Waiting on comparable sales.", "Hannah Weiss"),
        new(Daniel, DealStage.Evaluating, 3, 2, 0, "Send repair scope to contractor", "Foundation looks fine. Kitchen is dated.", "Omar Siddiq"),
        new(Daniel, DealStage.Evaluating, 13, 3, 2, "Review numbers with investor", "Investor undecided on rehab budget.", "Bianca Moretti"),
        new(Daniel, DealStage.OfferMade, 2, 1, 1, "Check for seller response", "Offer sent by email.", "Curtis Bell"),
        new(Daniel, DealStage.OfferMade, 6, 5, -2, "Call seller about offer", "No reply to the offer yet.", "Mei Tanaka"),
        new(Daniel, DealStage.OfferMade, 9, 2, 3, "Ask for a decision", "Seller is waiting on another buyer.", "Andre Fontaine"),
        new(Daniel, DealStage.OfferMade, 1, 1, null, null, "Verbal offer given on site.", "Rosa Delgado"),
        new(Daniel, DealStage.Negotiating, 3, 0, 1, "Send revised terms", "Seller countered above our number.", "Kevin Marsh"),
        new(Daniel, DealStage.Negotiating, 7, 6, -4, "Reply to counteroffer", "Counter received, needs investor sign-off.", "Priscilla Nguyen"),
        new(Daniel, DealStage.Negotiating, 12, 1, 2, "Agree closing date", "Price agreed, timing still open.", "Samuel Adeyemi"),
        new(Daniel, DealStage.UnderContract, 9, 3, 5, "Confirm inspection", "Contract signed. Earnest money in.", "Dolores Vega"),
        new(Daniel, DealStage.UnderContract, 18, 10, -1, "Chase title company", "Title search has a lien question.", "Frank Kowalski"),
        new(Daniel, DealStage.UnderContract, 34, 4, 6, "Reschedule closing", "Closing slipped on lender paperwork.", "Imani Carter"),
        new(Daniel, DealStage.Closed, 6, 6, null, null, "Closed and funded.", "Peter Lindqvist"),
        new(Daniel, DealStage.Closed, 20, 20, null, null, "Closed on schedule.", "Yvonne Harris"),
        new(Daniel, DealStage.FellThrough, 4, 4, null, null, "Seller accepted a higher offer elsewhere.", "Marcus Webb"),
        new(Daniel, DealStage.FellThrough, 15, 15, null, null, "Inspection found major foundation damage.", "Elena Petrova"),
        new(Daniel, DealStage.FellThrough, 30, 30, null, null, "Seller decided not to sell.", "Harold Kim"),
        new(Jordan, DealStage.Lead, 5, 4, 1, "Send intro letter", "Absentee owner.", "Joanne Pierce"),
        new(Jordan, DealStage.Evaluating, 11, 8, -6, "Visit property", "Tenant access needed.", "Rashid Karim"),
        new(Jordan, DealStage.OfferMade, 2, 1, 2, "Follow up on offer", "Offer delivered in person.", "Tessa Romero"),
        new(Jordan, DealStage.Negotiating, 4, 2, 0, "Call listing agent", "Back and forth on repairs credit.", "Gordon Blake"),
        new(Jordan, DealStage.UnderContract, 10, 2, 8, "Order survey", "Under contract, survey pending.", "Anita Shah"),
        new(Jordan, DealStage.FellThrough, 8, 8, null, null, "Buyer financing was withdrawn.", "Colin Ferris"),
    ];

    public static List<Property> LoadProperties(string path) =>
        JsonSerializer.Deserialize<List<Property>>(File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower })!;

    public static List<Agent> Agents() =>
    [
        new() { Id = Daniel, Name = "Daniel", Role = Role.Agent },
        new() { Id = Jordan, Name = "Jordan", Role = Role.Agent },
        new() { Id = Priya, Name = "Priya", Role = Role.Manager },
    ];

    public static List<Deal> Deals(IReadOnlyList<Property> properties, DateTime utcNow)
    {
        if (properties.Count != Specs.Length)
            throw new InvalidOperationException($"Expected {Specs.Length} properties, found {properties.Count}.");

        var today = BusinessClock.Today(utcNow);
        return properties.Zip(Specs, (property, spec) =>
        {
            var entered = utcNow.AddDays(-spec.DaysInStage);
            var touched = utcNow.AddDays(-spec.DaysSinceTouch);
            var hasOffer = spec.Stage is DealStage.OfferMade or DealStage.Negotiating
                or DealStage.UnderContract or DealStage.Closed;

            return new Deal
            {
                PropertyId = property.Id,
                Property = property,
                OwnerId = spec.Owner,
                SellerName = spec.Seller,
                Stage = spec.Stage,
                StageEnteredAt = entered,
                LastTouchAt = touched,
                NextStep = spec.NextStep,
                NextStepDue = spec.DueIn is { } days ? today.AddDays(days) : null,
                OfferAmount = hasOffer ? Math.Round(property.ListPrice * 0.92m / 500) * 500 : null,
                Activities =
                [
                    new() { ActorId = spec.Owner, Type = ActivityType.Created, Text = "Deal added to pipeline.", At = entered.AddDays(-7) },
                    new() { ActorId = spec.Owner, Type = ActivityType.StageChange, Text = $"Moved to {spec.Stage}.", ToStage = spec.Stage, At = entered },
                    new() { ActorId = spec.Owner, Type = ActivityType.Note, Text = spec.Note, At = touched },
                ],
            };
        }).ToList();
    }

    /// <summary>Seeds only an empty database, so a redeploy never overwrites saved changes.</summary>
    public static async Task SeedIfEmptyAsync(AppDbContext db, string propertiesPath, DateTime utcNow)
    {
        if (await db.Agents.AnyAsync()) return;

        db.Agents.AddRange(Agents());
        db.Deals.AddRange(Deals(LoadProperties(propertiesPath), utcNow));
        await db.SaveChangesAsync(); // one transaction: all or nothing
    }
}
