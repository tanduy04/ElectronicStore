namespace ElectronicStore.Infrastructure.Health;

public static class HealthTags
{
    /// <summary>Checks of the services the app depends on, as opposed to the process merely running.</summary>
    public const string Ready = "ready";
}
