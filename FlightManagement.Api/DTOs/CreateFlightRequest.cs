namespace FlightManagement.Api.DTOs;

public class CreateFlightRequest
{
    public string AirlineName { get; set; } = string.Empty;
    public string FlightNumber { get; set; } = string.Empty;
    public string AircraftType { get; set; } = string.Empty;

    public string FromCity { get; set; } = string.Empty;
    public string ToCity { get; set; } = string.Empty;

    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }

    public decimal Price { get; set; }
    public string Currency { get; set; } = "AUD";

    public int AvailableSeats { get; set; }
    public int TotalSeats { get; set; }

    public string Status { get; set; } = "Scheduled";
    public string Terminal { get; set; } = string.Empty;
    public string Gate { get; set; } = string.Empty;

    public bool IsRefundable { get; set; }
    public string CabinClass { get; set; } = "Economy";
}