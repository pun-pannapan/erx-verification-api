namespace Erx.Verification.Application.Options
{
    public class NdidRPOptions
    {
        public bool EnableNdidCheckAutoApprove { get; set; }
        public string Endpoint { get; set; }
        public string ApiKey { get; set; }
        public string PartnerId { get; set; }
        public string PartnerSecret { get; set; }
        public string PartnerNodeId { get; set; }
        public decimal MinIal { get; set; }
        public decimal MinAal { get; set; }
        public int Mode { get; set; }
    }
}
