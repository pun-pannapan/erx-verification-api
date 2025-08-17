namespace Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand
{
    public class IdentificationChangeRequest
    {
        public string Id { get; set; }
        public string LaserId { get; set; }
        public string ThaiTaxId { get; set; }
        public string DateOfExpiry { get; set; }
    }
}
