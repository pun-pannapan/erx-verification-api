using Erx.Verification.Domain.Enums;
using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification
{
    public class Document
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public VerificationDocumentType? Type { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string FileUrl { get; set; }
        public string? FileName { get; set; }
    }
}
