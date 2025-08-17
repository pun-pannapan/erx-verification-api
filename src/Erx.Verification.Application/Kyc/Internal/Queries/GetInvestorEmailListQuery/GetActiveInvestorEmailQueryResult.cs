using System.Collections.Generic;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetInvestorEmailListQuery
{
    public class GetInvestorEmailListQueryResult
    {
        public int Count { get; set; }
        public List<string> Emails { get; set; }
    }
}
