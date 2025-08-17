namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class Spouse
    {
        public string TitleCode { get; set; }
        public string TitleDescription { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public bool IsRisk3Occupation { get; set; }
    }
}
