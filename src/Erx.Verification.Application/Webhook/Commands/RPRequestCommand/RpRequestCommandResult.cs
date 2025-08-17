using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Application.Webhook.Commands.RPRequestCommand
{
    public class RpRequestCommandResult
    {
        public RPRequestCommandResultHeader Header { get; set; }
    }

    public class RPRequestCommandResultHeader
    {
        [JsonPropertyName("partnerTxnUid")]
        public string PartnerTransactionUserId { get; set; }

        [JsonPropertyName("partnerId")]
        public string PartnerId { get; set; }

        [JsonPropertyName("statusCode")]
        public string StatusCode { get; set; }

        [JsonPropertyName("errorCode")]
        public string ErrorCode { get; set; }

        [JsonPropertyName("errorDesc")]
        public string ErrorDesc { get; set; }

        [JsonPropertyName("responseDt")]
        public string ResponseDt { get; set; }
    }
}
