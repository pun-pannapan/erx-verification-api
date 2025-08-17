namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class Income
    {
        public string IncomeRangeId { get; set; }
        public string CountryCode { get; set; }
        public string SourceOfIncomeId { get; set; }
        public string SourceOfIncomeDescription { get; set; }
    }
}
