using Domain.DTOs.User;
using Infrastructure.Response;

namespace Infrastructure.Interfaces;

public interface IAuthService
{
    Task<Response<string>> RegisterUserAsync(RegisterDto dto);
    Task<Response<string>> Login(LoginDto dto);
}