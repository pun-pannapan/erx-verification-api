using Erx.Verification.Domain.Models.Verification.Kyc;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IExternalIdentityService
    {
        Task<KycApplication> CheckApplicationAsync(KycApplication application, bool forceUpdate = false);
    }
}
