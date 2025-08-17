namespace Erx.Verification.Application.Mobile.Queries.GetUserAccountQuery
{
    public class GetUserAccountQueryResult
    {
        public bool LoyaltyEnabled { get; set; }
        public int VerificationLevel { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; }
    }
}
