using Erx.Verification.Domain.ApexObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IApexService
    {
        Task LoyaltyEnable(int accountId, string accountName, bool isEnable);
        Task<ApexGetLevel1> GetLevel1Async(int instrumentId);
        Task<List<ApexAccountPosition>> GetAccountPositionsAsync(int accountId);
        Task<List<ApexAccountInfo>> GetAccountInfosAsync(string oktaId, bool throwIfNotSuccess = true);
        Task UpdateAccountInfoAsync(ApexAccountInfo account);
        Task SetUserInfoAsync(ApexUserInfoResponse user);
        Task<ApexUserInfoResponse> GetUserInfoAsync(string oktaId, string email = null);
        Task<ApexUserInfoResponse> RegisterUserAsync(string oktaId, string email);
        Task<bool> CancelAllOrdersAsync(int accountId);
    }
}
