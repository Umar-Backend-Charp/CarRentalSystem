using Domain.DTOs.Car;
using Domain.Filters;
using Infrastructure.Response;

namespace Infrastructure.Interfaces;

public interface ICarService
{
    Task<Response<string>> CreateCarAsync(CreateCarDto dto);
    Task<Response<string>> UpdateCarAsync(UpdateCarDto dto);
    Task<Response<string>> DeleteCarAsync(string id);
    Task<Response<GetCarDto>> GetCarByIdAsync(string id);
    Task<PaginationResponse<List<GetCarDto>>> GetCarsAsync(CarFilter filter);
}