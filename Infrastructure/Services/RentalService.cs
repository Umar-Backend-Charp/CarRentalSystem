using System.Net;
using AutoMapper;
using Domain.DTOs.Rental;
using Domain.Entities;
using Domain.Enums;
using Domain.Filters;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class RentalService(DataContext context, IMapper mapper, ILogger<RentalService> logger) : IRentalService
{
    public async Task<Response<string>> CreateRentalAsync(CreateRentalDto dto)
    {
        logger.LogInformation("Попытка создания аренды");
        
        var user = await context.Users.FindAsync(dto.UserId);
        if (user is null)
        {
            logger.LogWarning("Пользователь не найден");
            return new Response<string>(HttpStatusCode.BadRequest, "Пользователь не найден");
        }

        if (!user.IsVerified)
        {
            logger.LogWarning("Пользователь не подтвержден");
            return new Response<string>(HttpStatusCode.BadRequest, "Пользователь не подтвержден. Для аренды необходимо подтвердить свой аккаунт");
        }
        
        var car = await context.Cars.FindAsync(dto.CarId);
        if (car is null)
        {
            logger.LogWarning("Машина не найдена");
            return new Response<string>(HttpStatusCode.BadRequest, "Машина не найдена");
        }
        
        var map = mapper.Map<Rental>(dto);
        map.CreatedAt = DateTime.UtcNow;
        map.TheUser = user;
        map.TheCar = car;
        
        var totalPrice = map.TheCar!.DailyPrice * (map.EndDate - map.StartDate).TotalDays;
        map.TotalPrice = totalPrice;
        
        await context.Rentals.AddAsync(map);
        var res = await context.SaveChangesAsync();
        if (res == 0)
        {
            logger.LogWarning("Ошибка при создании аренды | {DateTime}", DateTime.Now);
            return new Response<string>(HttpStatusCode.BadRequest, "Failed to create rental");
        }
        
        logger.LogInformation("Аренда создана успешно | {DateTime}", DateTime.Now);
        return new Response<string>(HttpStatusCode.OK, "Successfully created rental");
    }

    public async Task<Response<string>> UpdateRentalAsync(UpdateRentalDto dto)
    {
        logger.LogInformation("Попытка обновления Rental");
        var oldRental = await context.Rentals.FindAsync(dto.Id);
        if (oldRental is null)
        {
            logger.LogWarning("Not found the rental to update");
            return new Response<string>(HttpStatusCode.NotFound, "Not found the rental to update");
        }

        mapper.Map(dto, oldRental);
        
        var res = await context.SaveChangesAsync();
        if (res <= 0)
        {
            logger.LogWarning("Failed to update rental");
            return new Response<string>(HttpStatusCode.BadRequest, "Failed to update rental");
        }
        
        logger.LogInformation("Updated rental");
        return new Response<string>(HttpStatusCode.OK, "Updated rental");
    }

    public async Task<Response<string>> CompleteRentalAsync(Guid id)
    {
        var theRent = await context.Rentals.FindAsync(id);
        if (theRent is null)
        {
            return new Response<string>(HttpStatusCode.NotFound, "Not found the car with such id");
        }

        theRent.Status = Status.Completed;

        var res = await context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Completed rental");
    }

    public async Task<Response<string>> CancelRentalAsync(Guid id)
    {
        var theRent = await context.Rentals.FindAsync(id);
        if (theRent is null)
        {
            return new Response<string>(HttpStatusCode.NotFound, "Not found the car with such id");
        }

        theRent.Status = Status.Cancelled;

        var res = await context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Cancelled rental");
    }

    // public async Task<Response<string>> DeleteRentalAsync(string rentalId)
    // {
    //     logger.LogInformation("Trying to delete rental");
    //     var rental = await context.Rentals.FindAsync(rentalId);
    //     if (rental is null)
    //     {
    //         logger.LogWarning("Not found the rental to delete");
    //         return new Response<string>(HttpStatusCode.NotFound, "Not found the rental to delete");
    //     }
    //     
    //     rental.IsDeleted = true;
    //     rental.UpdatedAt = DateTime.UtcNow;
    //     
    //     var res = await context.SaveChangesAsync();
    //     if (res <= 0)
    //     {
    //         logger.LogWarning("Failed to delete rental");
    //         return new Response<string>(HttpStatusCode.BadRequest, "Failed to delete rental");
    //     }
    //     
    //     logger.LogInformation("Successfully deleted rental");
    //     return new Response<string>(HttpStatusCode.BadRequest, "Successfully deleted rental");
    // }

    public async Task<Response<GetRentalDto>> GetRentalByIdAsync(Guid rentalId)
    {
        logger.LogInformation("Trying to get rental");
        var theRent = await context.Rentals.FindAsync(rentalId);
        if (theRent is null)
        {
            logger.LogWarning("Not found the rental");
            return new Response<GetRentalDto>(HttpStatusCode.NotFound, "Not found the rental");
        }

        var dto = mapper.Map<GetRentalDto>(theRent);
        logger.LogInformation("Get rental");
        return new Response<GetRentalDto>(dto);
    }

    public async Task<PaginationResponse<List<GetRentalDto>>> GetAllRentalsAsync(RentalFilter filter)
    {
        var rentList = context.Rentals.Where(x => !x.IsDeleted).AsQueryable();
        rentList = rentList.Where(r => r.Status == filter.Status);

        var totalRecord = await rentList.CountAsync();
        var skip = (filter.PageNumber - 1) * filter.PageSize;

        var res = await rentList.Skip(skip).Take(filter.PageSize).ToListAsync();

        if (!res.Any())
        {
            return new PaginationResponse<List<GetRentalDto>>(HttpStatusCode.NotFound, "Rentals not found");
        }

        var dtoList = mapper.Map<List<GetRentalDto>>(res);
        return new PaginationResponse<List<GetRentalDto>>(dtoList, filter.PageNumber, filter.PageSize, totalRecord);
    }
}