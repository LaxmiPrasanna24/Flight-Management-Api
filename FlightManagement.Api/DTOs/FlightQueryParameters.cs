namespace FlightManagement.Api.DTOs;

public class FlightQueryParameters
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public string? FromCity { get; set; }
    public string? ToCity { get; set; }
    public string? Status { get; set; }
    public string? Search { get; set; }
    public string? SortBy { get; set; }
}