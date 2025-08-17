namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class SuitabilityQuestion
    {
        public int Number { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public int Score { get; set; }
    }
}
