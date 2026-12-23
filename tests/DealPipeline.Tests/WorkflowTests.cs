using DealPipeline.Api.Domain;
using static DealPipeline.Api.Domain.DealStage;

namespace DealPipeline.Tests;

public class WorkflowTests
{
    // 12:00 in Chicago on 23 December.
    private static readonly DateTime Now = new(2026, 12, 23, 18, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = new(2026, 12, 23);

    /// <summary>The transition table from docs/PLAN.md, written out independently of the code.</summary>
    private static readonly Dictionary<DealStage, DealStage[]> Allowed = new()
    {
        [Lead] = [Evaluating, FellThrough],
        [Evaluating] = [OfferMade, Lead, FellThrough],
        [OfferMade] = [Negotiating, UnderContract, Evaluating, FellThrough],
        [Negotiating] = [UnderContract, OfferMade, FellThrough],
        [UnderContract] = [Closed, Negotiating, FellThrough],
        [Closed] = [],
        [FellThrough] = [Evaluating],
    };

    public static TheoryData<DealStage, DealStage> EveryPair()
    {
        var data = new TheoryData<DealStage, DealStage>();
        foreach (var from in Enum.GetValues<DealStage>())
            foreach (var to in Enum.GetValues<DealStage>())
                data.Add(from, to);
        return data;
    }

    private static Deal DealIn(DealStage stage) => new()
    {
        PropertyId = "P001",
        SellerName = "Test Seller",
        Stage = stage,
        StageEnteredAt = Now.AddDays(-2),
        LastTouchAt = Now.AddDays(-2),
        NextStep = Workflow.IsOpen(stage) ? "Old step" : null,
        NextStepDue = Workflow.IsOpen(stage) ? Today : null,
        OfferAmount = stage is OfferMade or Negotiating or UnderContract or Closed ? 100_000m : null,
    };

    /// <summary>A request that supplies everything the move asks for.</summary>
    private static MoveCommand Complete(Deal deal, DealStage to) => new(
        deal.Stage, to,
        Workflow.RequiresReason(deal.Stage, to) ? "Because" : null,
        to == OfferMade ? 120_000m : null,
        Workflow.IsOpen(to) ? "Call seller" : null,
        Workflow.IsOpen(to) ? Today : null);

    [Theory, MemberData(nameof(EveryPair))]
    public void Only_the_planned_transitions_are_accepted(DealStage from, DealStage to)
    {
        var deal = DealIn(from);

        var error = Workflow.Move(deal, Complete(deal, to), 1, Now);

        if (Allowed[from].Contains(to))
        {
            Assert.Null(error);
            Assert.Equal(to, deal.Stage);
            Assert.Equal((Now, Now), (deal.StageEnteredAt, deal.LastTouchAt));
            var entry = Assert.Single(deal.Activities);
            Assert.Equal((ActivityType.StageChange, (DealStage?)from, (DealStage?)to), (entry.Type, entry.FromStage, entry.ToStage));
        }
        else
        {
            Assert.NotNull(error);
            Assert.Equal(from, deal.Stage);
            Assert.Empty(deal.Activities);
        }
    }

    [Theory]
    [InlineData(Evaluating, Lead)]
    [InlineData(OfferMade, Evaluating)]
    [InlineData(Negotiating, OfferMade)]
    [InlineData(UnderContract, Negotiating)]
    [InlineData(Lead, FellThrough)]
    [InlineData(FellThrough, Evaluating)]
    public void Backward_fall_through_and_revive_need_a_reason(DealStage from, DealStage to)
    {
        var deal = DealIn(from);

        var error = Workflow.Move(deal, Complete(deal, to) with { Reason = "  " }, 1, Now);

        Assert.Equal("Give a reason for this move.", error);
        Assert.Equal(from, deal.Stage);
    }

    [Fact]
    public void A_new_offer_needs_an_amount_even_if_an_old_one_is_on_file()
    {
        var deal = DealIn(Evaluating);
        deal.OfferAmount = 90_000m;

        Assert.NotNull(Workflow.Move(deal, Complete(deal, OfferMade) with { OfferAmount = null }, 1, Now));
    }

    [Fact]
    public void Stepping_back_from_negotiating_keeps_the_offer_on_file()
    {
        var deal = DealIn(Negotiating);

        Assert.Null(Workflow.Move(deal, Complete(deal, OfferMade) with { OfferAmount = null }, 1, Now));
        Assert.Equal(100_000m, deal.OfferAmount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(2_000_000_000)]
    public void Impossible_offer_amounts_are_refused(int amount)
    {
        var deal = DealIn(Evaluating);

        Assert.NotNull(Workflow.Move(deal, Complete(deal, OfferMade) with { OfferAmount = amount }, 1, Now));
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("  ", 0)]
    [InlineData("Call", null)]
    [InlineData("Call", -1)]
    public void Moving_into_an_open_stage_needs_a_next_step_dated_today_or_later(string? step, int? dueIn)
    {
        var deal = DealIn(Lead);
        var due = dueIn is { } days ? Today.AddDays(days) : (DateOnly?)null;

        Assert.NotNull(Workflow.Move(deal, Complete(deal, Evaluating) with { NextStep = step, NextStepDue = due }, 1, Now));
        Assert.Equal(Lead, deal.Stage);
    }

    [Theory]
    [InlineData(UnderContract, Closed)]
    [InlineData(Lead, FellThrough)]
    public void Ending_a_deal_clears_its_next_step(DealStage from, DealStage to)
    {
        var deal = DealIn(from);

        Assert.Null(Workflow.Move(deal, Complete(deal, to), 1, Now));
        Assert.Null(deal.NextStep);
        Assert.Null(deal.NextStepDue);
    }

    [Fact]
    public void A_note_is_a_touch_and_is_added_to_history()
    {
        var deal = DealIn(Lead);

        Assert.Null(Workflow.AddNote(deal, "  Spoke to seller.  ", 1, Now));
        Assert.Equal(Now, deal.LastTouchAt);
        Assert.Equal("Spoke to seller.", Assert.Single(deal.Activities).Text);
    }

    [Fact]
    public void Empty_and_oversized_notes_are_refused()
    {
        var deal = DealIn(Lead);

        Assert.NotNull(Workflow.AddNote(deal, " ", 1, Now));
        Assert.NotNull(Workflow.AddNote(deal, new string('x', Workflow.MaxNoteLength + 1), 1, Now));
        Assert.Empty(deal.Activities);
    }

    [Fact]
    public void Rescheduling_is_recorded_but_is_not_a_touch()
    {
        var deal = DealIn(Lead);

        Assert.Null(Workflow.SetNextStep(deal, "Call again", Today.AddDays(3), 1, Now));
        Assert.Equal(Now.AddDays(-2), deal.LastTouchAt);
        Assert.Equal(("Call again", (DateOnly?)Today.AddDays(3)), (deal.NextStep, deal.NextStepDue));
        Assert.Equal(ActivityType.NextStep, Assert.Single(deal.Activities).Type);
    }

    [Theory]
    [InlineData(Lead, -1)]
    [InlineData(Closed, 1)]
    [InlineData(FellThrough, 1)]
    public void Next_steps_are_refused_in_the_past_or_on_finished_deals(DealStage stage, int dueIn)
    {
        var deal = DealIn(stage);

        Assert.NotNull(Workflow.SetNextStep(deal, "Call", Today.AddDays(dueIn), 1, Now));
        Assert.Empty(deal.Activities);
    }

    [Fact]
    public void Only_the_owning_agent_can_edit_and_the_manager_can_only_view()
    {
        var owner = new Agent { Id = 1, Name = "A", Role = Role.Agent };
        var other = new Agent { Id = 2, Name = "B", Role = Role.Agent };
        var manager = new Agent { Id = 3, Name = "M", Role = Role.Manager };
        var deal = DealIn(Lead);
        deal.OwnerId = 1;

        Assert.Equal((true, true), (Access.CanView(owner, deal), Access.CanEdit(owner, deal)));
        Assert.Equal((false, false), (Access.CanView(other, deal), Access.CanEdit(other, deal)));
        Assert.Equal((true, false), (Access.CanView(manager, deal), Access.CanEdit(manager, deal)));
    }
}
