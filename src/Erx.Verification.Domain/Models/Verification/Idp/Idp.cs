using Erx.Verification.Domain.Attributes;
using Erx.Verification.Domain.DataTransferObjects;

namespace Erx.Verification.Domain.Models.Verification
{
    [ContainerName("idp")]
    public class Idp : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string NodeId { get; set; }
        public string NodeName { get; set; }
        public string? NodeNameTH { get; set; }
        public string AppName { get; set; }
        public string NodeImage { get; set; }
        public SupportInformation Information { get; set; }
    }
}
