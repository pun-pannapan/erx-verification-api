using Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationChangeRequestByIdQuery
{
    public class GetKycApplicationChangeRequestByIdQueryResult
    {
        public GetKycApplicationByIdQueryResult Before { get; set; }
        public GetKycApplicationByIdQueryResult After { get; set; }
    }
}
