using Domain.DTOs.Car;
using Domain.Entities;
using Domain.Filters;
using Infrastructure.Interfaces;
using Infrastructure.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarController(ICarService carService) : ControllerBase
{

    [AllowAnonymous]
    [HttpGet]
    public async Task<PaginationResponse<List<GetCarDto>>> GetAllCarsAsync([FromQuery] CarFilter filter)
    {
        return await carService.GetCarsAsync(filter);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<Response<GetCarDto>> GetCarByIdAsync(string id)
    {
        return await carService.GetCarByIdAsync(id);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<Response<string>> CreateCarAsync([FromForm] CreateCarDto dto)
    {
        return await carService.CreateCarAsync(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch]
    public async Task<Response<string>> UpdateCarAsync([FromForm] UpdateCarDto dto)
    {
        return await carService.UpdateCarAsync(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<Response<string>> DeleteCarAsync(string id)
    {
        return await carService.DeleteCarAsync(id);
    }
}