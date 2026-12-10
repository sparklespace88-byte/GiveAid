using Microsoft.EntityFrameworkCore;

namespace GiveAid.Services;

// Non-generic view of a page of results, used by the shared pagination partial.
public interface IPagedResult
{
    int PageIndex { get; }
    int TotalPages { get; }
    int TotalCount { get; }
    int PageSize { get; }
    bool HasPrevious { get; }
    bool HasNext { get; }
}

// One page of results plus the numbers the pagination controls need.
public class PagedList<T> : List<T>, IPagedResult
{
    public int PageIndex { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }
    public int PageSize { get; }

    public PagedList(List<T> items, int totalCount, int pageIndex, int pageSize)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalCount = totalCount;
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        AddRange(items);
    }

    public bool HasPrevious => PageIndex > 1;
    public bool HasNext => PageIndex < TotalPages;

    public static async Task<PagedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize = 10)
    {
        pageIndex = Math.Max(1, pageIndex);
        var count = await source.CountAsync();
        var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        return new PagedList<T>(items, count, Math.Min(pageIndex, totalPages), pageSize);
    }
}
