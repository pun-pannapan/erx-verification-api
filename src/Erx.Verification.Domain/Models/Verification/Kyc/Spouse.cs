namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class Spouse
    {
        public MasterDataWithDescription Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public MasterDataWithDescription Occupation { get; set; }
        public MasterDataWithDescription BusinessType { get; set; }
        public MasterDataWithDescription JobTitle { get; set; }
        public string CompanyName { get; set; }
        public bool? IsRisk3Occupation { get; set; }
    }
}
