namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class FamilyInformation
    {
        public bool? IsMarried { get; set; }
        public Spouse Spouse { get; set; }
        public Pep Pep { get; set; }
        public Aml Aml { get; set; }
        public bool IsUltimateBeneficialOwner { get; set; }
    }
}
