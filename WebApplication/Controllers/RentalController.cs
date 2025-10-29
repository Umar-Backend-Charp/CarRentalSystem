using Domain.DTOs.Rental;
using Domain.Filters;
using Infrastructure.Interfaces;
using Infrastructure.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RentalController(IRentalService rentalService) : ControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<PaginationResponse<List<GetRentalDto>>> GetAllRentalsAsync([FromQuery] RentalFilter filter)
    {
        return await rentalService.GetAllRentalsAsync(filter);
    }

    [Authorize(Roles = "User, Admin")]
    [HttpGet("{id}")]
    public async Task<Response<GetRentalDto>> GetRentalByIdAsync(Guid id)
    {
        return await rentalService.GetRentalByIdAsync(id);
    }

    [Authorize(Roles = "User, Admin")]
    [HttpPost]
    public async Task<Response<string>> CreateRentalAsync(CreateRentalDto dto)
    {
        return await rentalService.CreateRentalAsync(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch]
    public async Task<Response<string>> UpdateRentalAsync(UpdateRentalDto dto)
    {
        return await rentalService.UpdateRentalAsync(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/complete")]
    public async Task<Response<string>> CompleteRentalAsync(Guid id)
    {
        return await rentalService.CompleteRentalAsync(id);
    }
    
    [Authorize(Roles = "Admin, User")]
    [HttpPatch("{id}/cancel")]
    public async Task<Response<string>> CancelRentalAsync(Guid id)
    {
        return await rentalService.CancelRentalAsync(id);
    }
}