using Erx.Verification.Domain.Enums;
using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.PassportValidateList
{
    public class PassportValidate
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public PassportValidateStatus Status { get; set; }
        public string VerifiedBy { get; set; }
        public string VerifiedMessage { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public string VerifiedById { get; set; }
    }
}
