namespace Erx.Verification.Infrastructure.Options
{
    public class BlobOptions
    {
        public string ContainerName { get; set; }
        public string AccountName { get; set; }
        public int SasExpirationInMins { get; set; }
        public int SasSkewInMins { get; set; }
        public string ApiKey { get; set; }
    }
}
