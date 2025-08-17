using Erx.Verification.Domain.DataTransferObjects;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IMatiService
    {
        Task<string> CreateVerificationAsync(string investorId, string applicationId, string matiReferenceId, bool isForceNew = false);
        Task<MatiUploadContentResult> UploadDocument(string verificationId, MatiVerificationContent contents, bool isForceNew = false);
        bool IsValidRequest(string data);
        Task<bool> RelayMessageAsync(string data);
    }
}
