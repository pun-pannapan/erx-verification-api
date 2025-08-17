using Erx.Verification.Domain.MySqlObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IMySqlRepository
    {
        Task<Dictionary<string, int>> GetAccountIdsDictionaryAsync();
        Task<Dictionary<int, string>> GetUsernamesDictionaryAsync();
        Task<AccountInformation> GetAccountInformationAsync(string oktaId, bool isCache = true);
        Task<LoyaltyProductInformation> GetLoyaltyTokenInformationAsync();
        Task<List<Position>> GetAccountPositionsAsync(int accountId);
        Task<List<Instrument>> GetInstrumentsAsync();
    }
}
