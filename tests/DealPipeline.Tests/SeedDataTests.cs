using DealPipeline.Api.Data;
using DealPipeline.Api.Domain;

namespace DealPipeline.Tests;

public class SeedDataTests
{
    private static readonly DateTime Now = new(2026, 12, 23, 18, 0, 0, DateTimeKind.Utc);

    private static List<Property> Properties() =>
        SeedData.LoadProperties(Path.Combine(AppContext.BaseDirectory, "seed", "properties.json"));

    private static List<Deal> Deals() => SeedData.Deals(Properties(), Now);

    [Fact]
    public void Imports_every_official_property_with_its_values()
    {
        var properties = Properties();

        Assert.Equal(30, properties.Select(p => p.Id).Distinct().Count());
        var first = properties[0];
        Assert.Equal(("P001", 156000m, 254000m, 25000m), (first.Id, first.ListPrice, first.ArvEstimate, first.RepairEstimate));
        Assert.All(properties, p => Assert.True(p.ListPrice > 0 && p.YearBuilt > 0 && p.Sqft > 0 && p.Address.Length > 0));
    }

    [Fact]
    public void Splits_deals_between_the_two_agents()
    {
        var byOwner = Deals().GroupBy(d => d.OwnerId).ToDictionary(g => g.Key, g => g.Count());

        Assert.Equal(24, byOwner[1]);
        Assert.Equal(6, byOwner[2]);
    }

    [Fact]
    public void Covers_every_stage_and_every_problem_case()
    {
        var deals = Deals();
        var today = BusinessClock.Today(Now);

        Assert.Equal(Enum.GetValues<DealStage>().Length, deals.Select(d => d.Stage).Distinct().Count());
        Assert.Contains(deals, d => d.IsOpen && d.NextStepDue < today);
        Assert.Contains(deals, d => d.IsOpen && d.NextStep is null);
    }

    [Fact]
    public void Closed_and_fallen_deals_have_no_next_step()
    {
        Assert.All(Deals().Where(d => !d.IsOpen), d => Assert.Null(d.NextStepDue));
    }

    [Fact]
    public void Value_is_the_offer_once_one_exists_otherwise_list_price()
    {
        var deals = Deals();

        Assert.All(deals.Where(d => d.Stage is DealStage.Lead or DealStage.Evaluating),
            d => Assert.Equal(d.Property.ListPrice, d.Value));
        Assert.All(deals.Where(d => d.Stage is DealStage.OfferMade or DealStage.Negotiating or DealStage.UnderContract),
            d => Assert.Equal(d.OfferAmount, d.Value));
    }

    [Theory]
    [InlineData("2026-12-23T05:59:00Z", "2026-12-22")]
    [InlineData("2026-12-23T06:00:00Z", "2026-12-23")]
    public void Today_follows_the_office_time_zone(string utc, string expected)
    {
        var now = DateTimeOffset.Parse(utc).UtcDateTime;

        Assert.Equal(DateOnly.Parse(expected), BusinessClock.Today(now));
    }
}
