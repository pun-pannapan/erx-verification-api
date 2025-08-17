using Erx.Verification.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class MatiVerification
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public IdentityStatus Status { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public List<MatiReference> References { get; set; }
    }

    public class MatiReference
    {
        public DateTime CreateDateTime { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public string Id { get; set; }
        public string MatiReferenceId { get; set; }
        public bool IsActive { get; set; }
        public List<UploadedContent> UploadedContents { get; set; }
        public List<MatiWebhook> Webhooks { get; set; }
    }

    public class UploadedContent
    {
        public bool IsSucceeded { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public FileType FileType { get; set; }
        public DateTime UploadedDateTime { get; set; }
        public string Code { get; set; }
        public string Details { get; set; }
    }
}
