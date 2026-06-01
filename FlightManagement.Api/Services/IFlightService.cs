using FlightManagement.Api.DTOs;
using FlightManagement.Api.Helpers;

namespace FlightManagement.Api.Services;

public interface IFlightService
{
    Task<ApiResponse<PagedResult<FlightResponse>>> GetAllAsync(FlightQueryParameters query);
    Task<ApiResponse<FlightResponse>> GetByIdAsync(int id);
    Task<ApiResponse<object>> CreateAsync(CreateFlightRequest request);
    Task<ApiResponse<FlightResponse>> UpdateAsync(int id, UpdateFlightRequest request);
    Task<ApiResponse<object>> DeleteAsync(int id);
}