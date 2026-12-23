namespace DealPipeline.Api.Domain;

public enum Role { Agent, Manager }

public enum DealStage { Lead, Evaluating, OfferMade, Negotiating, UnderContract, Closed, FellThrough }

public enum ActivityType { Created, Note, StageChange, NextStep }

public class Agent
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public Role Role { get; set; }
}

/// <summary>Fields mirror data/properties.json. ARV, repair and rent are estimates.</summary>
public class Property
{
    public required string Id { get; set; }
    public required string Address { get; set; }
    public required string City { get; set; }
    public required string State { get; set; }
    public required string Zip { get; set; }
    public required string PropertyType { get; set; }
    public int Beds { get; set; }
    public decimal Baths { get; set; }
    public int Sqft { get; set; }
    public int YearBuilt { get; set; }
    public int LotSqft { get; set; }
    public decimal ListPrice { get; set; }
    public decimal ArvEstimate { get; set; }
    public decimal RepairEstimate { get; set; }
    public decimal RentEstimateMonthly { get; set; }
    public int DaysListed { get; set; }
    public required string Status { get; set; }
    public required string Source { get; set; }
}

public class Deal
{
    public int Id { get; set; }
    public required string PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public int OwnerId { get; set; }
    public Agent Owner { get; set; } = null!;
    public required string SellerName { get; set; }
    public DealStage Stage { get; set; }
    public DateTime StageEnteredAt { get; set; }
    /// <summary>Last note or stage move. Rescheduling a next step does not change it.</summary>
    public DateTime LastTouchAt { get; set; }
    public string? NextStep { get; set; }
    public DateOnly? NextStepDue { get; set; }
    public decimal? OfferAmount { get; set; }
    public List<Activity> Activities { get; set; } = [];

    public bool IsOpen => Stage is not (DealStage.Closed or DealStage.FellThrough);

    /// <summary>Offer amount once an offer exists, otherwise list price.</summary>
    public decimal Value =>
        Stage is not (DealStage.Lead or DealStage.Evaluating) && OfferAmount is { } offer
            ? offer
            : Property.ListPrice;
}

public class Activity
{
    public int Id { get; set; }
    public int DealId { get; set; }
    public int ActorId { get; set; }
    public ActivityType Type { get; set; }
    public required string Text { get; set; }
    public DealStage? FromStage { get; set; }
    public DealStage? ToStage { get; set; }
    public DateTime At { get; set; }
}
