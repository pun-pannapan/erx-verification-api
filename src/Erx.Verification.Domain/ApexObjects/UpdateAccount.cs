namespace Erx.Verification.Domain.ApexObjects
{
    public class UpdateAccount
    {
        public int AccountId { get; set; }
        public int LoyaltyProductId { get; set; }
        public bool LoyaltyEnabled { get; set; }
    }
}
