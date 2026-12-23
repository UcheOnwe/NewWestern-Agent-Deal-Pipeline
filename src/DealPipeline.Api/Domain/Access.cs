namespace DealPipeline.Api.Domain;

/// <summary>Who may see and change a deal. The demo user header only picks which agent this applies to.</summary>
public static class Access
{
    public static bool CanView(Agent user, Deal deal) => user.Role == Role.Manager || deal.OwnerId == user.Id;

    /// <summary>Totals across all agents are for the manager only.</summary>
    public static bool CanViewOverview(Agent user) => user.Role == Role.Manager;

    public static bool CanEdit(Agent user, Deal deal) => user.Role == Role.Agent && deal.OwnerId == user.Id;
}
