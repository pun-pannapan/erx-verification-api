using Erx.Verification.Application.Kyc.Shared.Models;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetOccupationQuery
{
    public class GetOccupationQueryResult
    {
        public string OccupationId { get; set; }
        public string OccupationDescription { get; set; }
        public string BusinessTypeId { get; set; }
        public string BusinessTypeDescription { get; set; }
        public string JobTitleId { get; set; }
        public string JobTitleDescription { get; set; }
        public Address CurrentAddress { get; set; }
        public Address HouseRegisteredAddress { get; set; }
        public Address CompanyAddress { get; set; }
        public string IncomeRangeId { get; set; }
        public string SourceOfIncomeId { get; set; }
        public string SourceOfIncomeDescription { get; set; }
        public string SourceOfIncomeCountryId { get; set; }
        public string EducationLevelId { get; set; }
        public string CompanyName { get; set; }
        public string InvestmentObjectiveId { get; set; }
        public string InvestmentObjectiveDescription { get; set; }
    }
}
