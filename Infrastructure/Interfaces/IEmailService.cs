using Infrastructure.Response;
namespace Infrastructure.Interfaces;

public interface IEmailService
{
    Task<string> SendEmailAsync(string to, string subject, string verificationPassword);
}
