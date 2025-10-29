using System.Net;
using AutoMapper;
using Domain.DTOs.User;
using Domain.Entities;
using Domain.Filters;
using Infrastructure.Data;
using Infrastructure.Helpers;
using Infrastructure.Interfaces;
using Infrastructure.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class UserService(
    DataContext context, 
    IMapper mapper, 
    ILogger<UserService> logger,
    IFileStorageService fileService,
    IEmailService emailService) : IUserService
{
    public async Task<Response<GetUserDto>> GetUserByIdAsync(string id)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Id.ToString() == id);
        if (user == null)
        {
            logger.LogWarning($"Пользователь с айди {id} не существует");
            return new Response<GetUserDto>(HttpStatusCode.NotFound, "Not Found");
        }
        var dtoUser = mapper.Map<GetUserDto>(user);
        return new Response<GetUserDto>(dtoUser);
    }

    public async Task<PaginationResponse<List<GetUserDto>>> GetAllUsersAsync(UserFilter filter)
    {
        var query = context.Users.Where(x => !x.IsDeleted).AsQueryable();
        if (!string.IsNullOrEmpty(filter.FullName))
        {
            query = query.Where(x => x.FullName.ToLower().Contains(filter.FullName.ToLower()));
        }

        if (!string.IsNullOrEmpty(filter.Email))
        {
            query = query.Where(x => x.Email.ToLower().Contains(filter.Email.ToLower()));
        }

        if (filter.Role.HasValue)
        {
            query = query.Where(x => x.Role == filter.Role.Value);
        }

        int totalRecord = await query.CountAsync();
        int skip = (filter.PageNumber - 1) * filter.PageSize;
        
        var res = await query.Skip(skip).Take(filter.PageSize).ToListAsync();
        
        if (!res.Any())
            return new PaginationResponse<List<GetUserDto>>(HttpStatusCode.NotFound, "Users not found");
        
        var usersMap = mapper.Map<List<GetUserDto>>(res);
        return new PaginationResponse<List<GetUserDto>>(usersMap, filter.PageNumber, filter.PageSize, totalRecord);
    }

    public async Task<Response<string>> UpdateUserAsync(UpdateUserDto dto)
    {
        var oldUser = await context.Users.FirstOrDefaultAsync(x => x.Id == dto.Id);
        if (oldUser == null)
        {
            logger.LogWarning($"Пользователь с айди {dto.Id} не найден для обновления");
            return new Response<string>(HttpStatusCode.NotFound, "User not found");
        }

        if (dto.ProfileImage != null)
        {
            if (!string.IsNullOrEmpty(oldUser.ProfileImagePath))
                await fileService.DeleteFileAsync(oldUser.ProfileImagePath);
            
            oldUser.ProfileImagePath = await fileService.SaveFileAsync(dto.ProfileImage, "images/avatars");
        }
        
        mapper.Map(dto, oldUser);
        
        oldUser.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        logger.LogInformation($"Пользователь с айди {dto.Id} был обновлен");
        return new Response<string>(HttpStatusCode.OK, "User updated");
    }

    public async Task<Response<string>> SendVerificationEmailAsync(Guid id)
    {
        try
        {
            var user = await context.Users.FindAsync(id);
            if (user is null)
            {
                return new Response<string>(HttpStatusCode.NotFound, "User not found");
            }
            var generatedCode = GeneratePassword.GenerateVerificationCode();
            await emailService.SendEmailAsync(user.Email, "Verification code", generatedCode);
            user.VerificationCode = generatedCode;
            await context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Sent verification code");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Something went wrong: {e}");
            return new Response<string>(HttpStatusCode.BadRequest, "Something went wrong");
        }
    }

    public async Task<Response<string>> Verify(Guid id, string code)
    {
        var user = await context.Users.FindAsync(id);
        if (user is null) 
            return new Response<string>(HttpStatusCode.NotFound, "Not found");
        
        if (user.IsVerified) 
            return new Response<string>(HttpStatusCode.BadRequest, "Already verified");
        
        var check = user.VerificationCode == code;

        if (!check)
            return new Response<string>(HttpStatusCode.BadRequest, "Wrong code");
        
        user.IsVerified = true;
        user.VerificationCode = string.Empty;
        await context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Verified successfully");
    }

    public async Task<Response<string>> DeleteUserAsync(string id)
    {
        var theUser = await context.Users.FirstOrDefaultAsync(u => u.Id.ToString() == id);
        if (theUser == null)
        {
            logger.LogWarning("Пользователь не найден для удаления");
            return new Response<string>(HttpStatusCode.NotFound, "User not found for delete");
        }
        theUser.IsDeleted = true;
        await context.SaveChangesAsync();
        logger.LogInformation($"Пользователь с айди {id} удален");
        return  new Response<string>(HttpStatusCode.OK, "User deleted");
    }
}
