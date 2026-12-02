using System.Linq;
using System.Linq.Expressions;

namespace SmartERP.API.Common;

public sealed record PaginationRequest(
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    bool SortDescending = false,
    string? Search = null)
{
    public int Page { get; init; } = Math.Max(1, Page);
    public int PageSize { get; init; } = Math.Clamp(PageSize, 1, 100);
}

public sealed record PaginatedResponse<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}

public static class PaginationExtensions
{
    public static PaginatedResponse<T> ToPaginatedResponse<T>(
        this IQueryable<T> query,
        PaginationRequest request)
    {
        var totalCount = query.Count();
        
        if (!string.IsNullOrWhiteSpace(request.SortBy))
        {
            query = query.OrderByProperty(request.SortBy, request.SortDescending);
        }

        var items = query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PaginatedResponse<T>(items, totalCount, request.Page, request.PageSize);
    }

    public static IQueryable<T> OrderByProperty<T>(this IQueryable<T> query, string propertyName, bool descending)
    {
        var parameter = Expression.Parameter(typeof(T), "x");
        var property = Expression.Property(parameter, propertyName);
        var lambda = Expression.Lambda(property, parameter);

        var methodName = descending ? "OrderByDescending" : "OrderBy";
        var resultExpression = Expression.Call(
            typeof(Queryable),
            methodName,
            [typeof(T), property.Type],
            query.Expression,
            Expression.Quote(lambda));

        return query.Provider.CreateQuery<T>(resultExpression);
    }
}