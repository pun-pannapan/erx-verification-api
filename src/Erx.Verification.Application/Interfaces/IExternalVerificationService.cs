using Erx.Verification.Domain.DataTransferObjects;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IExternalVerificationService
    {
        Task<ExternalVerificationResponse> DopaAsync(ExternalVerificationRequest request);
        Task<ExternalVerificationResponse> LedAsync(ExternalVerificationRequest request);
        Task<ExternalVerificationResponse> ComplyAdvantageAsync(ExternalVerificationRequest request);
        Task<ExternalVerificationResponse> AmloAsync(ExternalVerificationRequest request);
    }
}
