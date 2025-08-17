namespace Erx.Verification.Infrastructure.Options
{
    public class CosmosDbOption
    {
        public string Endpoint { get; set; }
        public string Key { get; set; }
        public string DatabaseName { get; set; }
        public int Throughput { get; set; }
    }
}
