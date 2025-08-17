using System.Collections.Generic;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetActiveInvestorEmailQuery
{
    public class GetActiveInvestorEmailQueryResult
    {
        public int Count { get; set; }
        public List<string> Emails { get; set; }
    }
}
