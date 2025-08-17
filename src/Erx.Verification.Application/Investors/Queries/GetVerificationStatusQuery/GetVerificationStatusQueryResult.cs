using Erx.Verification.Domain.Enums;

namespace Erx.Verification.Application.Investors.Queries.GetVerificationStatusQuery
{
    public class GetVerificationStatusQueryResult
    {
        public VerificationStatus Status { get; set; }
        public VerificationChannel? Channel { get; set; }
        public bool IsVerificationLevel1 { get; set; }
        public bool IsVerificationLevel2 { get; set; }
    }
}
