namespace Erx.Verification.Domain.MySqlObjects
{
    public class LoyaltyProductInformation
    {
        public int OmsId { get; set; }
        public int ProductId { get; set; }
        public string Symbol { get; set; }
        public decimal Discount { get; set; }
        public bool IsEnabled { get; set; }
    }
}
