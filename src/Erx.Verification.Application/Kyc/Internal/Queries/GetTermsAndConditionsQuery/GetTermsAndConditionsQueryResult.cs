using System;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetTermsAndConditionsQuery
{
    internal class GetTermsAndConditionsQueryResult
    {
        public bool? IsAcceptedTermsAndConditions { get; set; }
        public DateTime? AcceptedTermsAndConditionsDateTime { get; set; }
    }
}
