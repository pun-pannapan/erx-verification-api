using Erx.Verification.Application.Kyc.Shared.Interfaces;

namespace Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand
{
    public class OccupationChangeRequest : IOccupation, ISourceOfIncome
    {
        public string OccupationId { get; set; }
        public string OccupationDescription { get; set; }
        public string BusinessTypeId { get; set; }
        public string BusinessTypeDescription { get; set; }
        public string JobTitleId { get; set; }
        public string JobTitleDescription { get; set; }
        public string CompanyName { get; set; }
        public string InvestmentObjectiveId { get; set; }
        public string InvestmentObjectiveDescription { get; set; }
        public string IncomeRangeId { get; set; }
        public string SourceOfIncomeCountryId { get; set; }
        public string SourceOfIncomeId { get; set; }
        public string SourceOfIncomeDescription { get; set; }
    }
}
