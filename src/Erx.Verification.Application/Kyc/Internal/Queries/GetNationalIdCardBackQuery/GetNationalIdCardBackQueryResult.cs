namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNationalIdCardBackQuery
{
    public class GetNationalIdCardBackQueryResult
    {
        public string LaserId { get; set; }
        public string ImageUrl { get; set; }
        public bool IsMatiSuccess { get; set; }
        public bool IsOcrSuccess { get; set; }
    }
}
