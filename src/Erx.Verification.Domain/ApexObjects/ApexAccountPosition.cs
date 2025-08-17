namespace Erx.Verification.Domain.ApexObjects;

public class ApexAccountPosition
{
    public int OMSId { get; set; }
    public int AccountId { get; set; }
    public string ProductSymbol { get; set; }
    public int ProductId { get; set; }
    public decimal Amount { get; set; }
    public decimal Hold { get; set; }
    public decimal PendingDeposits { get; set; }
    public decimal PendingWithdraws { get; set; }
    public decimal TotalDayDeposits { get; set; }
    public decimal TotalMonthDeposits { get; set; }
    public decimal TotalYearDeposits { get; set; }
    public decimal TotalDayDepositNotional { get; set; }
    public decimal TotalMonthDepositNotional { get; set; }
    public decimal TotalYearDepositNotional { get; set; }
    public decimal TotalDayWithdraws { get; set; }
    public decimal TotalMonthWithdraws { get; set; }
    public decimal TotalYearWithdraws { get; set; }
    public decimal TotalDayWithdrawNotional { get; set; }
    public decimal TotalMonthWithdrawNotional { get; set; }
    public decimal TotalYearWithdrawNotional { get; set; }
    public int NotionalProductId { get; set; }
    public string NotionalProductSymbol { get; set; }
    public decimal NotionalValue { get; set; }
    public decimal NotionalHoldAmount { get; set; }
    public decimal NotionalRate { get; set; }
    public decimal TotalDayTransferNotional { get; set; }
}
