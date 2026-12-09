namespace ElectronicStore.Infrastructure.Time;

/// <summary>
/// The system clock, with "local" meaning the store's time zone rather than the server's. Business dates
/// (order and import dates, sale windows, daily order codes, statistics) are store wall-clock time whatever
/// time zone the container runs in; technical timestamps use <see cref="TimeProvider.GetUtcNow"/>.
/// </summary>
internal sealed class StoreTimeProvider(TimeZoneInfo storeTimeZone) : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone => storeTimeZone;
}
