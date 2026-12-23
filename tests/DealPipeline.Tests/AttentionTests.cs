using DealPipeline.Api.Domain;
using static DealPipeline.Api.Domain.DealStage;

namespace DealPipeline.Tests;

public class AttentionTests
{
    private static readonly DateTime Now = new(2026, 12, 23, 18, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = new(2026, 12, 23);

    private static Deal Deal(DealStage stage = Lead, int untouched = 0, int inStage = 0, int? dueIn = 2, string id = "P001") => new()
    {
        PropertyId = id,
        SellerName = "Test Seller",
        Stage = stage,
        LastTouchAt = Now.AddDays(-untouched),
        StageEnteredAt = Now.AddDays(-inStage),
        NextStep = dueIn is null ? null : "Call",
        NextStepDue = dueIn is { } days ? Today.AddDays(days) : null,
    };

    [Theory]
    [InlineData(Lead, 7, 14)]
    [InlineData(Evaluating, 5, 10)]
    [InlineData(OfferMade, 3, 7)]
    [InlineData(Negotiating, 3, 10)]
    [InlineData(UnderContract, 7, 30)]
    public void Stale_and_stuck_start_strictly_after_the_limit(DealStage stage, int staleLimit, int stuckLimit)
    {
        Assert.Equal(AttentionLevel.OnTrack, AttentionRules.For(Deal(stage, staleLimit, stuckLimit), Today).Level);
        Assert.Equal(AttentionLevel.Watch, AttentionRules.For(Deal(stage, untouched: staleLimit + 1), Today).Level);
        Assert.Equal(AttentionLevel.Watch, AttentionRules.For(Deal(stage, inStage: stuckLimit + 1), Today).Level);
    }

    [Theory]
    [InlineData(-1, AttentionLevel.ActNow)]
    [InlineData(0, AttentionLevel.DueToday)]
    [InlineData(1, AttentionLevel.OnTrack)]
    [InlineData(null, AttentionLevel.ActNow)]
    public void The_next_step_date_decides_urgency(int? dueIn, AttentionLevel expected)
    {
        Assert.Equal(expected, AttentionRules.For(Deal(dueIn: dueIn), Today).Level);
    }

    [Theory]
    [InlineData(Closed)]
    [InlineData(FellThrough)]
    public void Finished_deals_never_raise_alerts(DealStage stage)
    {
        var attention = AttentionRules.For(Deal(stage, untouched: 90, inStage: 90, dueIn: null), Today);

        Assert.Equal((AttentionLevel.None, (int?)null), (attention.Level, attention.Rank));
        Assert.Empty(attention.Reasons);
    }

    [Fact]
    public void Reasons_name_every_problem_in_words()
    {
        var reasons = AttentionRules.For(Deal(Lead, untouched: 9, inStage: 15, dueIn: -1), Today).Reasons;

        Assert.Equal(["Next step overdue by 1 day", "No touch for 9 days (limit 7)", "In Lead for 15 days (limit 14)"], reasons);
    }

    [Fact]
    public void Days_are_counted_on_office_calendar_dates()
    {
        var deal = Deal();
        // 23:00 on 15 December in Chicago is already 16 December in UTC: 8 office days ago, not 7.
        deal.LastTouchAt = new DateTime(2026, 12, 16, 5, 0, 0, DateTimeKind.Utc);

        Assert.Equal(AttentionLevel.Watch, AttentionRules.For(deal, Today).Level);
    }

    [Fact]
    public void Morning_order_is_overdue_oldest_first_then_missing_then_neglected_then_due_today()
    {
        Deal[] deals =
        [
            Deal(id: "fine"),
            Deal(id: "today", dueIn: 0),
            Deal(id: "stale", untouched: 8),
            Deal(id: "missing", dueIn: null),
            Deal(id: "late", dueIn: -1),
            Deal(id: "later", dueIn: -6),
        ];

        var order = AttentionRules.InMorningOrder(deals, Today).Select(x => x.Deal.PropertyId);

        Assert.Equal(["later", "late", "missing", "stale", "today", "fine"], order);
    }
}
