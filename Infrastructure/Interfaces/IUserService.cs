using Domain.DTOs.User;
using Domain.Filters;
using Infrastructure.Response;

namespace Infrastructure.Interfaces;

public interface IUserService
{
    Task<Response<GetUserDto>> GetUserByIdAsync(string id);
    Task<PaginationResponse<List<GetUserDto>>> GetAllUsersAsync(UserFilter filter);
    Task<Response<string>> UpdateUserAsync(UpdateUserDto dto);
    Task<Response<string>> SendVerificationEmailAsync(Guid id);
    Task<Response<string>> Verify(Guid id, string code);
    Task<Response<string>> DeleteUserAsync(string id);
}