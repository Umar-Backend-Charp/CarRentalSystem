using System.Net;
using AutoMapper;
using Domain.DTOs.Car;
using Domain.Entities;
using Domain.Filters;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CarService(
    DataContext context,
    IMapper mapper,
    IFileStorageService fileService,
    ILogger<CarService> logger) : ICarService
{
    public async Task<Response<string>> CreateCarAsync(CreateCarDto dto)
    {
        var mappedCar = mapper.Map<CreateCarDto, Car>(dto);
        mappedCar.CreatedAt = DateTime.UtcNow;
        if (dto.Image != null) mappedCar.ImagePath = await fileService.SaveFileAsync(dto.Image, "images/cars");
        
        await context.Cars.AddAsync(mappedCar);
        var res = await context.SaveChangesAsync();

        if (res <= 0)
        {
            logger.LogError("Failed to add Car");
            return new Response<string>(HttpStatusCode.BadRequest, "Failed to add Car");
        }
        
        logger.LogInformation("Added Car");
        return new Response<string>(HttpStatusCode.OK, "Successfully added a car");
    }

    public async Task<Response<string>> UpdateCarAsync(UpdateCarDto dto)
    {
        var oldCar = await context.Cars.FindAsync(dto.Id);
        if (oldCar == null)
        {
            logger.LogWarning($"Not found car with id {dto.Id}");
            return new Response<string>(HttpStatusCode.NotFound, $"Not Found car with id {dto.Id}");
        }

        if (dto.Image != null)
        {
            if (!string.IsNullOrEmpty(oldCar.ImagePath))
                await fileService.DeleteFileAsync(oldCar.ImagePath);
            
            oldCar.ImagePath = await fileService.SaveFileAsync(dto.Image, "images/cars");
        }
        
        mapper.Map(dto, oldCar);
        oldCar.UpdatedAt = DateTime.UtcNow;
        
        var res = await context.SaveChangesAsync();
        if (res <= 0)
        {
            logger.LogWarning("Failed to update car");
            return new Response<string>(HttpStatusCode.BadRequest, "Failed to update a Car");
        }
        
        logger.LogInformation("Updated Car");
        return new Response<string>(HttpStatusCode.OK, "Successfully updated a car");
    }

    public async Task<Response<string>> DeleteCarAsync(string id)
    {
        var theCar = await context.Cars.FirstOrDefaultAsync(c => c.Id.ToString() == id);
        if (theCar is null)
        {
            logger.LogWarning("Not found the car with id {Id}", id);
            return new Response<string>(HttpStatusCode.NotFound, "Not found the car with id {Id}");
        }
        
        theCar.IsDeleted = true;
        
        var res = await context.SaveChangesAsync();
        if (res <= 0)
        {
            logger.LogWarning("Failed to delete car");
            return new Response<string>(HttpStatusCode.BadRequest, "Failed to delete a car");
        }
        
        logger.LogInformation("Deleted the car");
        return new Response<string>(HttpStatusCode.OK, "Successfully deleted the car");
    }

    public async Task<Response<GetCarDto>> GetCarByIdAsync(string id)
    {
        var theCar = await context.Cars.FirstOrDefaultAsync(c => c.Id.ToString() == id);
        if (theCar is null)
        {
            logger.LogWarning("Not found the car");
            return new Response<GetCarDto>(HttpStatusCode.NotFound, "Not found the car");
        }

        var mappedCar = mapper.Map<GetCarDto>(theCar);
        return new Response<GetCarDto>(mappedCar);
    }
    

    public async Task<PaginationResponse<List<GetCarDto>>> GetCarsAsync(CarFilter filter)
    {
        var query = context.Cars.Where(c => !c.IsDeleted).AsQueryable();
        if (!query.Any())
        {
            return new PaginationResponse<List<GetCarDto>>(HttpStatusCode.NotFound, "No Cars found");
        }
        
        query = query.Where(c => c.IsAvailable == filter.IsAvailable);
        if (!string.IsNullOrEmpty(filter.Brand))
            query = query.Where(c => c.Brand.ToLower().Contains(filter.Brand.ToLower()));
        
        if (!string.IsNullOrEmpty(filter.Model))
            query = query.Where(c => c.Model.ToLower().Contains(filter.Model.ToLower()));
        
        if (filter.Year.HasValue)
            query = query.Where(c => c.Year >= filter.Year.Value);
        
        if (filter.MinDailyPrice.HasValue)
            query = query.Where(c => c.DailyPrice >= filter.MinDailyPrice.Value);
        
        if (filter.MaxDailyPrice.HasValue)
            query = query.Where(c => c.DailyPrice <= filter.MaxDailyPrice.Value);

        var totalRecord = await query.CountAsync();
        var skip = (filter.PageNumber - 1) * filter.PageSize;
        var result = await query.Skip(skip).Take(filter.PageSize).ToListAsync();
        
        if (!result.Any())
        {
            return new PaginationResponse<List<GetCarDto>>(HttpStatusCode.NotFound, "Not found the cars");
        }

        var carsMap = mapper.Map<List<GetCarDto>>(result);
        return new PaginationResponse<List<GetCarDto>>(carsMap, filter.PageNumber, filter.PageSize, totalRecord);
    }
}