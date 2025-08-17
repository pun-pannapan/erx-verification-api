using Erx.Verification.Domain.Attributes;
using System;

namespace Erx.Verification.Domain.Models.Verification.Rp
{
    [ContainerName("rp-request")]
    public class RpRequest : IBaseModel
    {
        public string Id { get; set; }
        public string RequestJson { get; set; }
        public string Endpoint { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
