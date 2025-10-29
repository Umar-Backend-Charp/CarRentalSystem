using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Domain.DTOs.User;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Helpers;
using Infrastructure.Interfaces;
using Infrastructure.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class AuthService(
    DataContext context, 
    IMapper mapper, 
    IConfiguration configuration, 
    IFileStorageService fileService) : IAuthService
{
    public async Task<Response<string>> RegisterUserAsync(RegisterDto dto)
    {
        var existingUser = await context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
        if (existingUser != null) return new Response<string>(HttpStatusCode.BadRequest,$"User with email {dto.Email} already exists");
        
        var newUser = mapper.Map<User>(dto);
        newUser.PasswordHash = PasswordHasher.Hash(dto.Password);

        if (dto.ProfileImage != null)
        {
           newUser.ProfileImagePath =  await fileService.SaveFileAsync(dto.ProfileImage, "images/avatars");
        }
        
        await context.Users.AddAsync(newUser);
        var result = await context.SaveChangesAsync();
        return result > 0
            ? new Response<string>(HttpStatusCode.OK, "User added")
            : new Response<string>(HttpStatusCode.BadRequest,$"Something went wrong");
    }

    public async Task<Response<string>> Login(LoginDto dto)
    {
        var existingUser = await context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
        if (existingUser == null) return new Response<string>(HttpStatusCode.BadRequest,$"Invalid email or password");
        var checkPassword = PasswordHasher.Verify(dto.Password, existingUser.PasswordHash);
        if (!checkPassword) return new Response<string>(HttpStatusCode.BadRequest,$"Invalid email or password");

        var token = GenerateJwtToken(existingUser);
        return new Response<string>(token);
    }

    public string GenerateJwtToken(User user)
    {
        var key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!);
        var securityKey = new SymmetricSecurityKey(key);
        var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>()
        {
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };
        
        var tokenDescriptions = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: creds);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenDescriptions);
        return tokenString;
    }
}