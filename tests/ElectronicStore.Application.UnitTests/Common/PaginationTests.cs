using ElectronicStore.Application.Common.Pagination;

namespace ElectronicStore.Application.UnitTests.Common;

public class PaginationTests
{
    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(20, 1, false)]
    [InlineData(21, 2, true)]
    public void Total_pages_round_up(int totalCount, int totalPages, bool hasNextPage)
    {
        var page = new PagedList<int>([], Page: 1, PageSize: 20, totalCount);

        Assert.Equal(totalPages, page.TotalPages);
        Assert.Equal(hasNextPage, page.HasNextPage);
    }

    [Fact]
    public void Map_keeps_the_paging_information()
    {
        var page = new PagedList<int>([1, 2], Page: 2, PageSize: 2, TotalCount: 5);

        var mapped = page.Map(i => i.ToString());

        Assert.Equal(["1", "2"], mapped.Items);
        Assert.Equal((2, 2, 5), (mapped.Page, mapped.PageSize, mapped.TotalCount));
    }

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(1, PagedQueryValidator.MaxPageSize, true)]
    [InlineData(0, 20, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, PagedQueryValidator.MaxPageSize + 1, false)]
    public void Paging_must_stay_in_range(int page, int pageSize, bool isValid)
    {
        var result = new PagedQueryValidator().Validate(new Paging(page, pageSize));

        Assert.Equal(isValid, result.IsValid);
    }

    private sealed record Paging(int Page, int PageSize) : IPagedQuery;
}
