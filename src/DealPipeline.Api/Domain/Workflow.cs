namespace DealPipeline.Api.Domain;

/// <summary>What the caller supplies when moving a deal. FromStage is the stage they were looking at.</summary>
public sealed record MoveCommand(
    DealStage FromStage, DealStage ToStage, string? Reason, decimal? OfferAmount, string? NextStep, DateOnly? NextStepDue);

/// <summary>
/// Stage moves, notes and next steps. Each method returns an error message and leaves the deal
/// untouched, or applies the change, appends to the history and returns null.
/// </summary>
public static class Workflow
{
    public const int MaxNoteLength = 2000;
    public const int MaxNextStepLength = 200;
    public const int MaxReasonLength = 500;
    public const decimal MaxOfferAmount = 1_000_000_000m;

    private static readonly Dictionary<DealStage, DealStage[]> Forward = new()
    {
        [DealStage.Lead] = [DealStage.Evaluating],
        [DealStage.Evaluating] = [DealStage.OfferMade],
        [DealStage.OfferMade] = [DealStage.Negotiating, DealStage.UnderContract],
        [DealStage.Negotiating] = [DealStage.UnderContract],
        [DealStage.UnderContract] = [DealStage.Closed],
    };

    private static readonly Dictionary<DealStage, DealStage> Back = new()
    {
        [DealStage.Evaluating] = DealStage.Lead,
        [DealStage.OfferMade] = DealStage.Evaluating,
        [DealStage.Negotiating] = DealStage.OfferMade,
        [DealStage.UnderContract] = DealStage.Negotiating,
    };

    public static bool IsOpen(DealStage stage) => stage is not (DealStage.Closed or DealStage.FellThrough);

    public static IReadOnlyList<DealStage> AllowedMoves(DealStage from)
    {
        if (from == DealStage.FellThrough) return [DealStage.Evaluating]; // revive
        if (!IsOpen(from)) return [];

        List<DealStage> moves = [.. Forward[from]];
        if (Back.TryGetValue(from, out var previous)) moves.Add(previous);
        moves.Add(DealStage.FellThrough);
        return moves;
    }

    /// <summary>Backward moves, fall-through and revive must say why.</summary>
    public static bool RequiresReason(DealStage from, DealStage to) =>
        to == DealStage.FellThrough
        || from == DealStage.FellThrough
        || (Back.TryGetValue(from, out var previous) && previous == to);

    /// <summary>A new offer needs an amount. Stepping back from Negotiating keeps the one on file.</summary>
    public static bool RequiresOfferAmount(Deal deal, DealStage to) =>
        to == DealStage.OfferMade && (deal.Stage != DealStage.Negotiating || deal.OfferAmount is null);

    public static string? Move(Deal deal, MoveCommand move, int actorId, DateTime utcNow)
    {
        var from = deal.Stage;
        var to = move.ToStage;
        if (!AllowedMoves(from).Contains(to)) return $"A deal cannot move from {Label(from)} to {Label(to)}.";

        var reason = Clean(move.Reason);
        if (RequiresReason(from, to) && reason is null) return "Give a reason for this move.";
        if (reason?.Length > MaxReasonLength) return $"Keep the reason under {MaxReasonLength} characters.";

        if (move.OfferAmount is not null && to != DealStage.OfferMade)
            return "An offer amount is only recorded when moving to Offer made.";
        if (RequiresOfferAmount(deal, to) && move.OfferAmount is null) return "Enter the offer amount.";
        if (move.OfferAmount is <= 0 or > MaxOfferAmount) return "The offer amount must be a positive dollar value.";

        var nextStep = Clean(move.NextStep);
        if (IsOpen(to))
        {
            if (CheckNextStep(nextStep, move.NextStepDue, BusinessClock.Today(utcNow)) is { } error) return error;
        }
        else if (nextStep is not null || move.NextStepDue is not null)
        {
            return $"A {Label(to)} deal cannot have a next step.";
        }

        deal.Stage = to;
        deal.StageEnteredAt = utcNow;
        deal.LastTouchAt = utcNow;
        deal.OfferAmount = move.OfferAmount ?? deal.OfferAmount;
        deal.NextStep = nextStep;
        deal.NextStepDue = IsOpen(to) ? move.NextStepDue : null;

        List<string> parts = [$"Moved from {Label(from)} to {Label(to)}."];
        if (reason is not null) parts.Add($"Reason: {reason}");
        if (move.OfferAmount is { } offer) parts.Add(FormattableString.Invariant($"Offer: ${offer:N0}."));
        if (nextStep is not null) parts.Add(FormattableString.Invariant($"Next step: {nextStep} (due {deal.NextStepDue:yyyy-MM-dd})."));
        Record(deal, actorId, ActivityType.StageChange, string.Join('\n', parts), utcNow, from, to);
        return null;
    }

    /// <summary>A note counts as a touch.</summary>
    public static string? AddNote(Deal deal, string? text, int actorId, DateTime utcNow)
    {
        var note = Clean(text);
        if (note is null) return "Write a note first.";
        if (note.Length > MaxNoteLength) return $"Keep the note under {MaxNoteLength} characters.";

        deal.LastTouchAt = utcNow;
        Record(deal, actorId, ActivityType.Note, note, utcNow);
        return null;
    }

    /// <summary>Rescheduling is not a touch, so a date cannot be pushed to hide neglect.</summary>
    public static string? SetNextStep(Deal deal, string? text, DateOnly? due, int actorId, DateTime utcNow)
    {
        if (!deal.IsOpen) return $"A {Label(deal.Stage)} deal cannot have a next step.";

        var nextStep = Clean(text);
        if (CheckNextStep(nextStep, due, BusinessClock.Today(utcNow)) is { } error) return error;

        deal.NextStep = nextStep;
        deal.NextStepDue = due;
        Record(deal, actorId, ActivityType.NextStep,
            FormattableString.Invariant($"Next step: {nextStep} (due {due:yyyy-MM-dd})."), utcNow);
        return null;
    }

    public static string Label(DealStage stage) => stage switch
    {
        DealStage.OfferMade => "Offer made",
        DealStage.UnderContract => "Under contract",
        DealStage.FellThrough => "Fell through",
        _ => stage.ToString(),
    };

    private static string? CheckNextStep(string? nextStep, DateOnly? due, DateOnly today)
    {
        if (nextStep is null || due is null) return "Enter a next step and its due date.";
        if (nextStep.Length > MaxNextStepLength) return $"Keep the next step under {MaxNextStepLength} characters.";
        return due < today ? "The due date must be today or later." : null;
    }

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static void Record(
        Deal deal, int actorId, ActivityType type, string text, DateTime at, DealStage? from = null, DealStage? to = null) =>
        deal.Activities.Add(new() { ActorId = actorId, Type = type, Text = text, At = at, FromStage = from, ToStage = to });
}
