using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IOktaService
    {
        Task<List<string>> GetGroupNamesAsync(string oktaId);
        Task DeleteUserAsync(string oktaId, CancellationToken token);
        Task<bool> ChangeUserPasswordAsync(string oktaId, string oldPassword, string newPassword, CancellationToken token);
        Task<bool> IsUserVerifiedAsync(string oktaId);
        Task AddUserToGroupAsync(string oktaId, string groupName);
        Task<string> GetEnrolledSmsMfaAsync(string oktaId);
        Task<string> EnrollSmsMfaAsync(string oktaId, string phone);
        Task ResendSmsMfaAsync(string oktaId, string factorId);
        Task<(bool, string)> VerifySmsAsync(string oktaId, string factorId, string token);
    }
}
