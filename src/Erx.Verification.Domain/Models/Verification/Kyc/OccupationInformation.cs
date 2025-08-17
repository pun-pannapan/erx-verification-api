namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class OccupationInformation
    {
        public MasterDataWithDescription Occupation { get; set; }
        public MasterDataWithDescription BusinessType { get; set; }
        public MasterDataWithDescription JobTitle { get; set; }
        public string CompanyName { get; set; }
        public AddressInformation CompanyAddress { get; set; }
        public IncomeInformation IncomeInformation { get; set; }
        public MasterData.MasterData EducationLevel { get; set; }
        public MasterDataWithDescription InvestmentObjective { get; set; }
    }
}
