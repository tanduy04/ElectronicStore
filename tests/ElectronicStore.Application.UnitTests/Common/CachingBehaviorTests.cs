using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Behaviors;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Constants;

namespace ElectronicStore.Application.UnitTests.Common;

public class CachingBehaviorTests
{
    private sealed record ListThings(int Page, bool PerRole = false) : ICacheableQuery
    {
        public string CacheKey => $"things:{Page}";

        public IReadOnlyCollection<string> CacheTags => ["things"];

        public TimeSpan CacheDuration => TimeSpan.FromMinutes(1);

        public bool IsCacheable => Page <= 2;

        public bool VariesByStaff => PerRole;
    }

    private sealed class DictionaryCache : ICacheService
    {
        public Dictionary<string, object?> Entries { get; } = [];

        public async Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory,
            IReadOnlyCollection<string> tags, TimeSpan duration, CancellationToken cancellationToken)
        {
            if (Entries.TryGetValue(key, out var cached))
                return (T)cached!;

            var value = await factory(cancellationToken);
            Entries[key] = value;
            return value;
        }

        public Task RemoveByTagsAsync(IReadOnlyCollection<string> tags, CancellationToken cancellationToken)
        {
            Entries.Clear();
            return Task.CompletedTask;
        }
    }

    private sealed class Caller(params string[] roles) : ICurrentUser
    {
        public bool IsAuthenticated => roles.Length > 0;

        public int? AccountId => IsAuthenticated ? 1 : null;

        public bool IsInRole(string role) => roles.Contains(role);
    }

    private readonly DictionaryCache _cache = new();
    private int _handlerRuns;

    private Task<TResponse> SendAsync<TResponse>(ListThings query, TResponse response, ICurrentUser? caller = null) =>
        new CachingBehavior<ListThings, TResponse>(_cache, caller ?? new Caller()).Handle(
            query, () => { _handlerRuns++; return Task.FromResult(response); }, CancellationToken.None);

    [Fact]
    public async Task The_second_read_is_served_from_the_cache()
    {
        await SendAsync(new ListThings(1), "first");
        var second = await SendAsync(new ListThings(1), "second");

        Assert.Equal("first", second);
        Assert.Equal(1, _handlerRuns);
    }

    [Fact]
    public async Task A_failure_is_not_cached()
    {
        var notFound = Result.Failure<string>(Error.NotFound("Thing.NotFound", "Thing not found."));

        var failed = await SendAsync(new ListThings(1), notFound);
        var found = await SendAsync(new ListThings(1), Result.Success("thing"));

        Assert.True(failed.IsFailure);
        Assert.Equal("thing", found.Value);
        Assert.Equal(2, _handlerRuns);
    }

    [Fact]
    public async Task Requests_that_are_not_worth_caching_always_reach_the_handler()
    {
        await SendAsync(new ListThings(3), "deep page");
        await SendAsync(new ListThings(3), "deep page");

        Assert.Equal(2, _handlerRuns);
        Assert.Empty(_cache.Entries);
    }

    [Fact]
    public async Task Staff_and_customers_get_separate_entries_when_the_result_differs()
    {
        await SendAsync(new ListThings(1, PerRole: true), "for staff", new Caller(RoleNames.Employee));
        var forCustomer = await SendAsync(new ListThings(1, PerRole: true), "for customers", new Caller("Customer"));

        Assert.Equal("for customers", forCustomer);
        Assert.Equal(["things:1:staff", "things:1:public"], _cache.Entries.Keys);
    }
}
