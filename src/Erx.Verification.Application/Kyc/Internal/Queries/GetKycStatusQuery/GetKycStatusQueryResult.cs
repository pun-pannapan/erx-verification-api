using System;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetKycStatusQuery
{
    public class GetKycStatusQueryResult
    {
        public bool IsCorporate { get; set; }
        public int RemainingDays { get; set; }
        public DateTime NextKycDateTime { get; set; }
    }
}
