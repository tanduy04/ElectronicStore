namespace ElectronicStore.Application.Common.Caching;

public static class CacheDurations
{
    /// <summary>Lists that only change through commands, which drop them at once.</summary>
    public static readonly TimeSpan Catalog = TimeSpan.FromMinutes(30);

    /// <summary>
    /// Products also change without a command touching them: stock and sales move with every order and a
    /// flash sale price starts and ends on its own. A short life keeps those figures close to real time.
    /// </summary>
    public static readonly TimeSpan Products = TimeSpan.FromMinutes(1);
}
