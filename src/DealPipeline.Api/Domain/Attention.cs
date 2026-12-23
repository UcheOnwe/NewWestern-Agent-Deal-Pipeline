namespace DealPipeline.Api.Domain;

public enum AttentionLevel { ActNow, Watch, DueToday, OnTrack, None }

/// <summary>Rank orders the morning list (lowest first). A null rank means the deal is not on it.</summary>
public sealed record Attention(AttentionLevel Level, int? Rank, IReadOnlyList<string> Reasons);

/// <summary>Computed on read from stored facts, never saved, so it cannot go out of date.</summary>
public static class AttentionRules
{
    private static readonly Dictionary<DealStage, (int Stale, int Stuck)> Limits = new()
    {
        [DealStage.Lead] = (7, 14),
        [DealStage.Evaluating] = (5, 10),
        [DealStage.OfferMade] = (3, 7),
        [DealStage.Negotiating] = (3, 10),
        [DealStage.UnderContract] = (7, 30),
    };

    public static Attention For(Deal deal, DateOnly today)
    {
        // Closed and Fell Through have no limits and never raise anything.
        if (!Limits.TryGetValue(deal.Stage, out var limit)) return new(AttentionLevel.None, null, []);

        var untouched = today.DayNumber - BusinessClock.Today(deal.LastTouchAt).DayNumber;
        var inStage = today.DayNumber - BusinessClock.Today(deal.StageEnteredAt).DayNumber;
        var missing = deal.NextStep is null || deal.NextStepDue is null;
        var overdueBy = missing ? 0 : Math.Max(0, today.DayNumber - deal.NextStepDue!.Value.DayNumber);
        var dueToday = !missing && deal.NextStepDue == today;
        var stale = untouched > limit.Stale;
        var stuck = inStage > limit.Stuck;

        List<string> reasons = [];
        if (overdueBy > 0) reasons.Add($"Next step overdue by {Days(overdueBy)}");
        if (missing) reasons.Add("No next step");
        if (stale) reasons.Add($"No touch for {Days(untouched)} (limit {limit.Stale})");
        if (stuck) reasons.Add($"In {Workflow.Label(deal.Stage)} for {Days(inStage)} (limit {limit.Stuck})");
        if (dueToday) reasons.Add("Next step due today");

        return overdueBy > 0 ? new(AttentionLevel.ActNow, 0, reasons)
            : missing ? new(AttentionLevel.ActNow, 1, reasons)
            : stale || stuck ? new(AttentionLevel.Watch, 2, reasons)
            : dueToday ? new(AttentionLevel.DueToday, 3, reasons)
            : new(AttentionLevel.OnTrack, null, reasons);
    }

    /// <summary>Overdue (oldest first), then no next step, then stale or stuck, then due today, then the rest.</summary>
    public static IEnumerable<(Deal Deal, Attention Attention)> InMorningOrder(IEnumerable<Deal> deals, DateOnly today) =>
        deals.Select(d => (Deal: d, Attention: For(d, today)))
            .OrderBy(x => x.Attention.Rank ?? int.MaxValue)
            .ThenBy(x => x.Deal.NextStepDue ?? DateOnly.MaxValue)
            .ThenBy(x => x.Deal.PropertyId, StringComparer.Ordinal);

    private static string Days(int count) => count == 1 ? "1 day" : $"{count} days";
}
