namespace DealPipeline.Api.Domain;

/// <summary>Due dates are calendar dates in the office time zone.</summary>
public static class BusinessClock
{
    private static readonly TimeZoneInfo Office = TimeZoneInfo.FindSystemTimeZoneById("America/Chicago");

    public static DateOnly Today(DateTime utcNow) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utcNow, Office));
}
