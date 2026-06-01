using FlightManagement.Api.DTOs;
using FlightManagement.Api.Models;

namespace FlightManagement.Api.Repositories;

public interface IFlightRepository
{
    Task<PagedResult<Flight>> GetAllAsync(FlightQueryParameters query);
    Task<Flight?> GetByIdAsync(int id);
    Task<bool> FlightNumberExistsAsync(string flightNumber);
    Task AddAsync(Flight flight);
    void Update(Flight flight);
    Task SaveChangesAsync();
}