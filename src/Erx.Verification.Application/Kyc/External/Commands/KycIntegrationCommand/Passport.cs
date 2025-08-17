namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class Passport
    {
        public string CountryCode { get; set; }
        public string PassportNumber { get; set; }
        public string DateOfBirth { get; set; }
        public string ExpiryDate { get; set; }
    }
}
