using Erx.Verification.Domain.Models.Verification.Kyc;

namespace Erx.Verification.Domain.Models.Verification.ChangeRequest
{
    public class KycApplicationChangeRequest : BaseChangeRequest
    {
        public KycApplication Before { get; set; }
        public KycApplication After { get; set; }
    }
}
