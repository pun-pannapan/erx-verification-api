namespace Erx.Verification.Domain.MySqlObjects
{
    public class AccountInformation
    {
        public bool LoyaltyEnabled { get; set; }
        public int VerificationLevel { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; }
    }
}
