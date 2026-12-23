namespace DealPipeline.Api.Domain;

/// <summary>Who may see and change a deal. The demo user header only picks which agent this applies to.</summary>
public static class Access
{
    public static bool CanView(Agent user, Deal deal) => user.Role == Role.Manager || deal.OwnerId == user.Id;

    public static bool CanEdit(Agent user, Deal deal) => user.Role == Role.Agent && deal.OwnerId == user.Id;
}
