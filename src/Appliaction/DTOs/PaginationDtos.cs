using System.Runtime.InteropServices.JavaScript;
using Core.Enums;

namespace Application.DTOs;

public class PaginationRequest
{
    private int _pageNumber = 1;
    private int _pageSize = 100;

    // The page number to return. Values below 1 are changed to 1.
    public int PageNumber
    {
        get => _pageNumber;
        set => _pageNumber = Math.Max(1, value);
    }

    // The maximum number of records returned on one page. Allowed range is 1 to 100.
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, 100);
    }

    // The property name used to sort the results, for example: Name, Email, or Id.
    public string? SortBy { get; set; }

    // When true, results are sorted from highest to lowest; otherwise lowest to highest.
    public bool SortDescending { get; set; }

    // Text used to search supported fields such as a user's name or email.
    public string? Search { get; set; }
}

public class PaginationRequestWithFilters : PaginationRequest
{
    public UserRoles? Role { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}

public class PaginationResponse<T>
{
    public List<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
