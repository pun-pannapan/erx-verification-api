using System;
using System.IO;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendTemplateEmailAsync(string fromName, string fromEmail, string templateId, object parameters,
            params string[] toEmails);

        Task<bool> SendEmailAsync(string subject, string content, params string[] toEmails);
        Task<bool> SendRejectEmailAsync(string toEmail, string fullName);
        Task<bool> SendTradeConfirmationAsync(string toEmail, string name, string datetime, Stream stream);
        Task<bool> SendIdentityVerificationSuccessAsync(string toEmail, string fullName);
        Task<bool> SendReKycNotificationEmailAsync(string toEmail, DateTime date);
    }
}
