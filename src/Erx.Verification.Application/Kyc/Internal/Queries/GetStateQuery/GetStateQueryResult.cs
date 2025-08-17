using Erx.Verification.Domain.Enums;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetStateQuery
{
    public class GetStateQueryResult
    {
        public string ApplicationId { get; set; }
        public KycState State { get; set; }
    }
}
