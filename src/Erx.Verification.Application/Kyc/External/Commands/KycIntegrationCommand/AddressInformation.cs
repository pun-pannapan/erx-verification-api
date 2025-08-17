namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class AddressInformation
    {
        public string CountryCode { get; set; }
        public ThailandAddress ThailandAddress { get; set; }
        public ForeignAddress ForeignAddress { get; set; }
    }
}
