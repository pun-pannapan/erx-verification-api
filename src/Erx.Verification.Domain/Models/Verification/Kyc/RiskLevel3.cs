using System.Collections.Generic;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class RiskLevel3 : IdentityVerification
    {
        public int RiskLevel { get; set; }
        public List<Approve> Approves { get; set; }
    }

    public enum ApproveStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
