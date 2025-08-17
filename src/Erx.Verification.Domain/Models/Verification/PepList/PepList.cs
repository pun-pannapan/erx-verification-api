using Erx.Verification.Domain.Attributes;

namespace Erx.Verification.Domain.Models.Verification.PepList
{
    [ContainerName("pep-list")]
    public class PepList : IBaseModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        [PartitionKey]
        public string Key { get; set; }
        public string IsThai { get; set; }
        public string Description { get; set; }
        public string RawData { get; set; }
        public string riskLevel { get; set; }
        public string disabled { get; set; }
        public string createdAt { get; set; }
        public string updatedAt { get; set; }
        public string listFrom { get; set; }
    }
}
