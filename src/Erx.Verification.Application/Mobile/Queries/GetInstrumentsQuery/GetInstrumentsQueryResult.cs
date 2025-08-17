namespace Erx.Verification.Application.Mobile.Queries.GetInstrumentsQuery
{
    public class GetInstrumentsQueryResult
    {
        public int Id { get; set; }
        public string Symbol { get; set; }
        public int Product1Id { get; set; }
        public int Product2Id { get; set; }
        public string Product1Symbol { get; set; }
        public string Product2Symbol { get; set; }
        public Level1 Level1 { get; set; }
    }

    public class Level1
    {
        public decimal LastTradedPx { get; set; }
        public decimal Rolling24HrPxChangePercent { get; set; }
        public decimal Rolling24HrPxChange { get; set; }
    }
}
