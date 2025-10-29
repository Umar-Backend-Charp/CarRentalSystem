using Domain.DTOs.User;
using Domain.Entities;
using Domain.Filters;
using Infrastructure.Interfaces;
using Infrastructure.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(
    IUserService userService,
    IAuthService authService
    )
{
    [Authorize(Roles = "Admin")]
    [HttpPost("register")]
    public async Task<Response<string>> Register([FromForm] RegisterDto user)
    {
        return await authService.RegisterUserAsync(user);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<Response<string>> Login([FromBody] LoginDto user)
    {
        return await authService.Login(user);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<PaginationResponse<List<GetUserDto>>> GetAllUsersAsync([FromQuery] UserFilter filter)
    {
        return await userService.GetAllUsersAsync(filter);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{id}")]
    public async Task<Response<GetUserDto>> GetUserByIdAsync(string id)
    {
        return await userService.GetUserByIdAsync(id);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch]
    public async Task<Response<string>> UpdateUserAsync(UpdateUserDto user)
    {
        return await userService.UpdateUserAsync(user);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("send-verification-code")]
    public async Task<Response<string>> SendVerificationCode(Guid id)
    {
        return await userService.SendVerificationEmailAsync(id);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("verify-user")]
    public async Task<Response<string>> VerifyUser(Guid id, string code)
    {
        return await userService.Verify(id, code);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteUserAsync(string id)
    {
        return await userService.DeleteUserAsync(id);
    }
}