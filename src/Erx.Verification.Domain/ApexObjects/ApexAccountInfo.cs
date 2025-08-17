namespace Erx.Verification.Domain.ApexObjects
{
    public class ApexAccountInfo
    {
        public int OMSID { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; }
        public object AccountHandle { get; set; }
        public object FirmId { get; set; }
        public object FirmName { get; set; }
        public string AccountType { get; set; }
        public int FeeGroupId { get; set; }
        public int ParentID { get; set; }
        public string RiskType { get; set; }
        public int VerificationLevel { get; set; }
        public int CreditTier { get; set; }
        public string FeeProductType { get; set; }
        public int FeeProduct { get; set; }
        public int RefererId { get; set; }
        public int LoyaltyProductId { get; set; }
        public bool LoyaltyEnabled { get; set; }
        public int PriceTier { get; set; }
    }
}
