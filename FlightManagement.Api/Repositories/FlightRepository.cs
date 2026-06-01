using FlightManagement.Api.Data;
using FlightManagement.Api.DTOs;
using FlightManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightManagement.Api.Repositories;

public class FlightRepository : IFlightRepository
{
    private readonly AppDbContext _context;

    public FlightRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Flight>> GetAllAsync(FlightQueryParameters query)
    {
        var flightsQuery = _context.Flights
            .Where(f => !f.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.FromCity))
        {
            flightsQuery = flightsQuery.Where(f => f.FromCity.Contains(query.FromCity));
        }

        if (!string.IsNullOrWhiteSpace(query.ToCity))
        {
            flightsQuery = flightsQuery.Where(f => f.ToCity.Contains(query.ToCity));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            flightsQuery = flightsQuery.Where(f => f.Status == query.Status);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            flightsQuery = flightsQuery.Where(f =>
                f.AirlineName.Contains(query.Search) ||
                f.FlightNumber.Contains(query.Search) ||
                f.FromCity.Contains(query.Search) ||
                f.ToCity.Contains(query.Search));
        }

        flightsQuery = query.SortBy?.ToLower() switch
        {
            "price" => flightsQuery.OrderBy(f => f.Price),
            "departuretime" => flightsQuery.OrderBy(f => f.DepartureTime),
            "airlinename" => flightsQuery.OrderBy(f => f.AirlineName),
            _ => flightsQuery.OrderBy(f => f.Id)
        };

        var totalRecords = await flightsQuery.CountAsync();

        var flights = await flightsQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResult<Flight>
        {
            Items = flights,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)query.PageSize)
        };
    }

    public async Task<Flight?> GetByIdAsync(int id)
    {
        return await _context.Flights
            .FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted);
    }

    public async Task<bool> FlightNumberExistsAsync(string flightNumber)
    {
        return await _context.Flights
            .AnyAsync(f => f.FlightNumber == flightNumber && !f.IsDeleted);
    }

    public async Task AddAsync(Flight flight)
    {
        await _context.Flights.AddAsync(flight);
    }

    public void Update(Flight flight)
    {
        _context.Flights.Update(flight);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}