namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class Pep
    {
        public bool? IsPep { get; set; }
        public MasterDataWithDescription Relationship { get; set; }
        public string Name { get; set; }
    }
}
