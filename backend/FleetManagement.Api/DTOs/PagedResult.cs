namespace FleetManagement.Api.DTOs;

/// <summary>Query parameters for the paged/sorted/filtered vehicle list (Part 3).</summary>
public class VehicleQueryParams
{
    /// <summary>Global keyword — matched against Make, Model, Color and VIN.</summary>
    public string? Search { get; set; }

    /// <summary>Column to sort by (e.g. make, model, year, price, mileage, status).</summary>
    public string SortBy { get; set; } = "createdAt";

    /// <summary>"asc" or "desc".</summary>
    public string SortDir { get; set; } = "desc";

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 6;
}

/// <summary>Envelope describing one page of results plus paging metadata.</summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
}
