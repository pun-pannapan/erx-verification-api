using System;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetFatcaTermsQuery
{
    public class GetFatcaTermsQueryResult
    {
        public bool? IsAcceptedTermsAndConditions { get; set; }
        public DateTime AcceptedTermsAndConditionsDateTime { get; set; }
    }
}
