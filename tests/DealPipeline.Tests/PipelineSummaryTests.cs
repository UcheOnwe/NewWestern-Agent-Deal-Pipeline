using DealPipeline.Api.Domain;
using static DealPipeline.Api.Domain.DealStage;

namespace DealPipeline.Tests;

public class PipelineSummaryTests
{
    private static readonly DateTime Now = new(2026, 12, 23, 18, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = new(2026, 12, 23);

    private static Deal Deal(DealStage stage, decimal listPrice, decimal? offer = null, int? dueIn = 2) => new()
    {
        PropertyId = "P001",
        SellerName = "Test Seller",
        Stage = stage,
        LastTouchAt = Now,
        StageEnteredAt = Now,
        NextStep = dueIn is null ? null : "Call",
        NextStepDue = dueIn is { } days ? Today.AddDays(days) : null,
        OfferAmount = offer,
        Property = new()
        {
            Id = "P001", Address = "1 Test St", City = "Town", State = "TX", Zip = "00000",
            PropertyType = "House", Status = "Active", Source = "Test", ListPrice = listPrice,
        },
    };

    [Fact]
    public void Counts_and_values_by_stage_use_the_offer_once_there_is_one()
    {
        var summary = PipelineSummary.From(
            [Deal(Lead, 100_000m), Deal(Lead, 50_000m), Deal(OfferMade, 200_000m, offer: 180_000m)], Today);

        Assert.Equal(new StageTotal(Lead, 2, 150_000m, 0), summary.Stages[(int)Lead]);
        Assert.Equal(new StageTotal(OfferMade, 1, 180_000m, 0), summary.Stages[(int)OfferMade]);
        Assert.Equal((3, 330_000m), (summary.OpenCount, summary.OpenValue));
    }

    [Fact]
    public void Totals_leave_out_closed_and_fallen_deals()
    {
        var summary = PipelineSummary.From(
            [Deal(Lead, 100_000m), Deal(Closed, 300_000m, dueIn: null), Deal(FellThrough, 400_000m, dueIn: null)], Today);

        Assert.Equal((1, 100_000m, 0), (summary.OpenCount, summary.OpenValue, summary.OpenFlagged));
        Assert.Equal(1, summary.Stages[(int)Closed].Count);
        Assert.Equal(1, summary.Stages[(int)FellThrough].Count);
    }

    [Fact]
    public void Flags_overdue_and_missing_next_steps_but_not_due_today()
    {
        var summary = PipelineSummary.From(
            [Deal(Lead, 1m, dueIn: -1), Deal(Lead, 1m, dueIn: null), Deal(Lead, 1m, dueIn: 0)], Today);

        Assert.Equal(2, summary.Stages[(int)Lead].Flagged);
        Assert.Equal(2, summary.OpenFlagged);
    }

    [Fact]
    public void Every_stage_is_listed_even_with_no_deals()
    {
        var summary = PipelineSummary.From([], Today);

        Assert.Equal(Enum.GetValues<DealStage>(), summary.Stages.Select(s => s.Stage));
        Assert.Equal(0, summary.OpenCount);
    }

    [Theory]
    [InlineData(Role.Manager, true)]
    [InlineData(Role.Agent, false)]
    public void Only_the_manager_gets_the_overview(Role role, bool expected)
    {
        Assert.Equal(expected, Access.CanViewOverview(new Agent { Id = 1, Name = "A", Role = role }));
    }
}
