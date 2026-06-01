using FlightManagement.Api.DTOs;
using FlightManagement.Api.Helpers;
using FlightManagement.Api.Models;
using FlightManagement.Api.Repositories;

namespace FlightManagement.Api.Services;

public class FlightService : IFlightService
{
    private readonly IFlightRepository _repository;

    public FlightService(IFlightRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse<PagedResult<FlightResponse>>> GetAllAsync(FlightQueryParameters query)
    {
        var result = await _repository.GetAllAsync(query);

        return new ApiResponse<PagedResult<FlightResponse>>
        {
            Success = true,
            Message = "Flights fetched successfully",
            Data = new PagedResult<FlightResponse>
            {
                Items = result.Items.Select(MapToResponse).ToList(),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalRecords = result.TotalRecords,
                TotalPages = result.TotalPages
            }
        };
    }

    public async Task<ApiResponse<FlightResponse>> GetByIdAsync(int id)
    {
        var flight = await _repository.GetByIdAsync(id);

        if (flight == null)
        {
            return new ApiResponse<FlightResponse>
            {
                Success = false,
                Message = "Flight not found"
            };
        }

        return new ApiResponse<FlightResponse>
        {
            Success = true,
            Message = "Flight found",
            Data = MapToResponse(flight)
        };
    }

    public async Task<ApiResponse<object>> CreateAsync(CreateFlightRequest request)
    {
        if (await _repository.FlightNumberExistsAsync(request.FlightNumber))
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = "Validation failed",
                Errors = new[] { "Flight number already exists" }
            };
        }

        var flight = new Flight
        {
            AirlineName = request.AirlineName,
            FlightNumber = request.FlightNumber,
            AircraftType = request.AircraftType,
            FromCity = request.FromCity,
            ToCity = request.ToCity,
            DepartureTime = request.DepartureTime,
            ArrivalTime = request.ArrivalTime,
            DurationMinutes = CalculateDuration(request.DepartureTime, request.ArrivalTime),
            Price = request.Price,
            Currency = request.Currency,
            AvailableSeats = request.AvailableSeats,
            TotalSeats = request.TotalSeats,
            Status = request.Status,
            Terminal = request.Terminal,
            Gate = request.Gate,
            IsRefundable = request.IsRefundable,
            CabinClass = request.CabinClass,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(flight);
        await _repository.SaveChangesAsync();

        return new ApiResponse<object>
        {
            Success = true,
            Message = "Flight created successfully",
            Data = new { flight.Id }
        };
    }

    public async Task<ApiResponse<FlightResponse>> UpdateAsync(int id, UpdateFlightRequest request)
    {
        var flight = await _repository.GetByIdAsync(id);

        if (flight == null)
        {
            return new ApiResponse<FlightResponse>
            {
                Success = false,
                Message = "Flight not found"
            };
        }

        flight.AirlineName = request.AirlineName;
        flight.AircraftType = request.AircraftType;
        flight.FromCity = request.FromCity;
        flight.ToCity = request.ToCity;
        flight.DepartureTime = request.DepartureTime;
        flight.ArrivalTime = request.ArrivalTime;
        flight.DurationMinutes = CalculateDuration(request.DepartureTime, request.ArrivalTime);
        flight.Price = request.Price;
        flight.Currency = request.Currency;
        flight.AvailableSeats = request.AvailableSeats;
        flight.TotalSeats = request.TotalSeats;
        flight.Status = request.Status;
        flight.Terminal = request.Terminal;
        flight.Gate = request.Gate;
        flight.IsRefundable = request.IsRefundable;
        flight.CabinClass = request.CabinClass;
        flight.UpdatedAt = DateTime.UtcNow;

        _repository.Update(flight);
        await _repository.SaveChangesAsync();

        return new ApiResponse<FlightResponse>
        {
            Success = true,
            Message = "Flight updated successfully",
            Data = MapToResponse(flight)
        };
    }

    public async Task<ApiResponse<object>> DeleteAsync(int id)
    {
        var flight = await _repository.GetByIdAsync(id);

        if (flight == null)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = "Flight not found"
            };
        }

        flight.IsDeleted = true;
        flight.UpdatedAt = DateTime.UtcNow;

        _repository.Update(flight);
        await _repository.SaveChangesAsync();

        return new ApiResponse<object>
        {
            Success = true,
            Message = "Flight deleted successfully"
        };
    }

    private static int CalculateDuration(DateTime departure, DateTime arrival)
    {
        return (int)(arrival - departure).TotalMinutes;
    }

    private static FlightResponse MapToResponse(Flight flight)
    {
        return new FlightResponse
        {
            Id = flight.Id,
            AirlineName = flight.AirlineName,
            FlightNumber = flight.FlightNumber,
            FromCity = flight.FromCity,
            ToCity = flight.ToCity,
            DepartureTime = flight.DepartureTime,
            ArrivalTime = flight.ArrivalTime,
            DurationMinutes = flight.DurationMinutes,
            Price = flight.Price,
            Currency = flight.Currency,
            AvailableSeats = flight.AvailableSeats,
            TotalSeats = flight.TotalSeats,
            Status = flight.Status
        };
    }
}