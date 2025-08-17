using Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery;

namespace Erx.Verification.Application.KycOps.Queries.GetReKycApplicationChangeRequestByIdQuery
{
    public class GetReKycApplicationChangeRequestByIdQueryResult
    {
        public GetKycApplicationByIdQueryResult Before { get; set; }
        public GetKycApplicationByIdQueryResult After { get; set; }
    }
}
