namespace Erx.Verification.Application.Kyc.Internal.Queries.GetFatcaQuery
{
    public class GetFatcaQueryResult
    {
        public bool? IsUsCitizen { get; set; }
        public bool? IsPermanentResident { get; set; }
        public bool? IsUsTaxPayer { get; set; }
        public bool? IsSurrenderedCitizenship { get; set; }

        public string W9Url { get; set; }
        public string W8BenUrl { get; set; }
        public string SurrenderCitizenshipUrl { get; set; }
    }
}
