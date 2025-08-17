namespace Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand
{
    public class FatcaChangeRequest
    {
        public bool? IsUsCitizen { get; set; }
        public bool? IsPermanentResident { get; set; }
        public bool? IsUsTaxPayer { get; set; }
        public bool? IsSurrenderedCitizenship { get; set; }
        public bool IsW9Verified { get; set; }
        public bool IsW8Verified { get; set; }
        public bool IsSurrenderCitizenshipVerified { get; set; }
    }
}
