namespace Erx.Verification.Domain.MySqlObjects
{
    public class Instrument
    {
        public int Id { get; set; }
        public string Symbol { get; set; }
        public int Product1Id { get; set; }
        public int Product2Id { get; set; }
        public string Product1Symbol { get; set; }
        public string Product2Symbol { get; set; }
    }
}
