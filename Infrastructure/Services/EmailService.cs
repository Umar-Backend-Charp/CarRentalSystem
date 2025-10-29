using System.Net;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Response;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace Infrastructure.Services;

public class EmailService(IOptions<SMTPConfigurationModel> smtpConfig) : IEmailService
{
    public async Task<string> SendEmailAsync(string to, string subject, string text)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(smtpConfig.Value.Username, smtpConfig.Value.Email));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart(TextFormat.Html)
            {
                Text = $"""
                       <div style="font-family:Arial; color:#333;">
                           <h2>Your verification code</h2>
                           <h3 style="color:#007bff;">{text}</h3>
                       </div>
                       """
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(smtpConfig.Value.Host, smtpConfig.Value.Port);
            await smtp.AuthenticateAsync(smtpConfig.Value.Email, smtpConfig.Value.Password);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);

            return "Sent email";
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error sending mail: {e}");
            return "Something went wrong";
        }
    }
}