using Erx.Verification.Domain.Attributes;
using System;

namespace Erx.Verification.Domain.Models.Verification.Rp
{
    public class RPCallbackResponse : IBaseModel
    {
        public string Id { get; set; }
        public string PartnerTransactionUserId { get; set; }
        public string PartnerId { get; set; }
        public string StatusCode { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorDesc { get; set; }
        public DateTime ResponseDt { get; set; }
    }

    [ContainerName("rp-callback-response")]
    public class RPCallbackResponseLog : IBaseModel
    {
        public string Id { get; set; }
        public string ResponseJson { get; set; }
        public string Endpoint { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
