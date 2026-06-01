using FlightManagement.Api.DTOs;
using FlightManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlightManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController : ControllerBase
{
    private readonly IFlightService _flightService;
    private readonly ILogger<FlightsController> _logger;

    public FlightsController(
        IFlightService flightService,
        ILogger<FlightsController> logger)
    {
        _flightService = flightService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] FlightQueryParameters query)
    {
        _logger.LogInformation("Fetching flights");
        var response = await _flightService.GetAllAsync(query);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("Fetching flight with ID: {Id}", id);
        var response = await _flightService.GetByIdAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateFlightRequest request)
    {
        _logger.LogInformation("Creating new flight");
        var response = await _flightService.CreateAsync(request);

        if (!response.Success)
        {
            return BadRequest(response);
        }

        return Ok(response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateFlightRequest request)
    {
        _logger.LogInformation("Updating flight with ID: {Id}", id);
        var response = await _flightService.UpdateAsync(id, request);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("Deleting flight with ID: {Id}", id);
        var response = await _flightService.DeleteAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }
}