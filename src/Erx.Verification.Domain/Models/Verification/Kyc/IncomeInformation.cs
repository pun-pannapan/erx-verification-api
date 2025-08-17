using Erx.Verification.Domain.Models.Verification.MasterData;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class IncomeInformation
    {
        public MasterData.MasterData IncomeRange { get; set; }
        public CountryMasterData Country { get; set; }
        public MasterDataWithDescription SourceOfIncome { get; set; }
    }
}
