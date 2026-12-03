using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Domain.UnitTests.Entities;

public class AccountTests
{
    private static Account NewAccount() => Account.Create("customer01", "c@test.local", "hash", roleId: 3);

    [Fact]
    public void New_account_is_active_local_and_has_the_default_avatar()
    {
        var account = NewAccount();

        Assert.True(account.IsActive);
        Assert.Equal("Local", account.LoginType);
        Assert.Equal(Account.DefaultAvatar, account.Avatar);
    }

    [Fact]
    public void Changing_avatar_never_hands_back_the_shared_default_for_deletion()
    {
        var account = NewAccount();

        var first = account.ChangeAvatar("a.png");
        var second = account.ChangeAvatar("b.png");

        Assert.Null(first);
        Assert.Equal("a.png", second);
        Assert.Equal("b.png", account.Avatar);
    }

    [Fact]
    public void Refresh_token_rotation_replaces_hash_and_expiry()
    {
        var account = NewAccount();
        account.AddRefreshToken("hash-1", new DateTime(2026, 1, 8));
        var token = Assert.Single(account.AccountTokens);

        token.Rotate("hash-2", new DateTime(2026, 1, 15));

        Assert.Equal("hash-2", token.RefreshToken);
        Assert.False(token.IsExpired(new DateTime(2026, 1, 10)));
        Assert.True(token.IsExpired(new DateTime(2026, 1, 16)));
    }

    [Fact]
    public void A_guest_can_be_linked_to_one_account_only()
    {
        var guest = Customer.CreateGuest(" Guest ", "0900000000", null);

        guest.LinkAccount(NewAccount(), "Member");

        Assert.Equal("Member", guest.FullName);
        Assert.Throws<InvalidOperationException>(() => guest.LinkAccount(NewAccount(), "Again"));
    }

    [Fact]
    public void Hiring_rejects_a_negative_salary()
    {
        var job = new EmployeeJob("Sales", -1, new DateOnly(2026, 1, 1), null);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Employee.Hire(NewAccount(), "Staff", new DateOnly(1995, 1, 1), "0800000000", job));
    }
}
