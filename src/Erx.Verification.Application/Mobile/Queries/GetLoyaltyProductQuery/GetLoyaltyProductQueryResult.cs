namespace Erx.Verification.Application.Mobile.Queries.GetLoyaltyProductQuery
{
    public class GetLoyaltyProductQueryResult
    {
        public int ProductId { get; set; }
        public string Symbol { get; set; }
        public decimal Discount { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsInvestorLoyaltyTokenEnabled { get; set; }
    }
}
