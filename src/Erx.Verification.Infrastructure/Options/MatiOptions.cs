namespace Erx.Verification.Infrastructure.Options
{
    internal class MatiOptions
    {
        public string Endpoint { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string MerchantSecret { get; set; }
        public string Environment { get; set; }
        public string RelayMessageUrl { get; set; }
    }
}
