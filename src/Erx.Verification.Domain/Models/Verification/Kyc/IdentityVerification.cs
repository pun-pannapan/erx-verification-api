using Erx.Verification.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class IdentityVerification
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public IdentityStatus Status { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public List<Reason> Reasons { get; set; }
    }
}
