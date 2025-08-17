namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class FamilyInformation
    {
        public bool IsMarried { get; set; }
        public Spouse Spouse { get; set; }
        public Aml Aml { get; set; }
        public bool IsPep { get; set; }
        public bool IsConfirmedUltimateBeneficialOwner { get; set; }
    }
}
