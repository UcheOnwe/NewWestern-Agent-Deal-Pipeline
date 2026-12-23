namespace DealPipeline.Api.Domain;

public sealed record StageTotal(DealStage Stage, int Count, decimal Value, int Flagged);

/// <summary>Counts and value by stage. Flagged deals are those at Act now or Watch.</summary>
public sealed record PipelineSummary(IReadOnlyList<StageTotal> Stages, int OpenCount, decimal OpenValue, int OpenFlagged)
{
    /// <summary>Every stage is listed, even when empty. Totals leave out Closed and Fell Through.</summary>
    public static PipelineSummary From(IReadOnlyCollection<Deal> deals, DateOnly today)
    {
        var stages = Enum.GetValues<DealStage>().Select(stage =>
        {
            var inStage = deals.Where(d => d.Stage == stage).ToList();
            return new StageTotal(stage, inStage.Count, inStage.Sum(d => d.Value),
                inStage.Count(d => AttentionRules.For(d, today).Level is AttentionLevel.ActNow or AttentionLevel.Watch));
        }).ToList();

        var open = stages.Where(s => Workflow.IsOpen(s.Stage)).ToList();
        return new(stages, open.Sum(s => s.Count), open.Sum(s => s.Value), open.Sum(s => s.Flagged));
    }
}
