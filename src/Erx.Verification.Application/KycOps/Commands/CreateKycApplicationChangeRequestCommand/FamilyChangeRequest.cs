namespace Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand
{
    public class FamilyChangeRequest
    {
        public bool IsMarried { get; set; }
        public SpouseChangeRequest Spouse { get; set; }
        public PepChangeRequest Pep { get; set; }
        public AmlChangeRequest Aml { get; set; }
    }
}
