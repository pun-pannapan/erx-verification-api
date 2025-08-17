namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class Fatca
    {
        public bool IsAcceptedTermsAndConditions { get; set; }
        public bool IsPermanentResident { get; set; }
        public bool IsSurrenderedCitizenship { get; set; }
        public bool IsUsCitizen { get; set; }
        public bool IsUsTaxPayer { get; set; }
    }
}
