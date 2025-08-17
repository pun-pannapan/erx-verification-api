namespace Erx.Verification.Application.Kyc.Shared.Interfaces
{
    public interface ISourceOfIncome
    {
        string SourceOfIncomeId { get; set; }
        string SourceOfIncomeDescription { get; set; }
        string SourceOfIncomeCountryId { get; set; }
        string IncomeRangeId { get; set; }
    }
}
