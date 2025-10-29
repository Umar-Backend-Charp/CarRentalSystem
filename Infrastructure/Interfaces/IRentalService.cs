using Domain.DTOs;
using Domain.DTOs.Rental;
using Domain.Entities;
using Domain.Filters;
using Infrastructure.Response;

namespace Infrastructure.Interfaces;

public interface IRentalService
{
    Task<Response<string>> CreateRentalAsync(CreateRentalDto rental);
    Task<Response<string>> UpdateRentalAsync(UpdateRentalDto rental);
    Task<Response<string>> CompleteRentalAsync(Guid id);
    Task<Response<string>> CancelRentalAsync(Guid id);
    Task<Response<GetRentalDto>> GetRentalByIdAsync(Guid rentalId);
    Task<PaginationResponse<List<GetRentalDto>>> GetAllRentalsAsync(RentalFilter filter);
}