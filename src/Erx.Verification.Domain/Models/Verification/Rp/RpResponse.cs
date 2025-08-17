using Erx.Verification.Domain.Attributes;
using System;

namespace Erx.Verification.Domain.Models.Verification.Rp
{
    [ContainerName("rp-response")]
    public class RpResponse : IBaseModel
    {
        public string Id { get; set; }
        public string ResponseJson { get; set; }
        public string Endpoint { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
