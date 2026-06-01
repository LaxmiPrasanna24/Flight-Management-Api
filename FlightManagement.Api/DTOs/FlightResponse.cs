namespace FlightManagement.Api.DTOs;

public class FlightResponse
{
    public int Id { get; set; }
    public string AirlineName { get; set; } = string.Empty;
    public string FlightNumber { get; set; } = string.Empty;
    public string FromCity { get; set; } = string.Empty;
    public string ToCity { get; set; } = string.Empty;
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int AvailableSeats { get; set; }
    public int TotalSeats { get; set; }
    public string Status { get; set; } = string.Empty;
}