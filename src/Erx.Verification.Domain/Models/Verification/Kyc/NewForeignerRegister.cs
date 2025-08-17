using Erx.Verification.Domain.Enums;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class NewForeignerRegister
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public NfcReaderStatus Status { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public ForeignerDocumentVerificationStatus DocumentVerificationStatus { get; set; }

        public List<object> Documents { get; set; }
    }
}
