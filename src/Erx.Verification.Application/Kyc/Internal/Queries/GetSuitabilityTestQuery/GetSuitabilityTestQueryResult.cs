namespace Erx.Verification.Application.Kyc.Internal.Queries.GetSuitabilityTestQuery
{
    public class GetSuitabilityTestQueryResult
    {
        public int Number { get; set; }
        public int Score { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}
