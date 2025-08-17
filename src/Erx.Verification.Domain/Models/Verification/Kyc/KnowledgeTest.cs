using Erx.Verification.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class KnowledgeTest
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public KnowledgeTestStatus Status { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public int? QuestionFormId { get; set; }
        public List<int> PassedQuestions { get; set; }
        public bool? IsKnowledgeTestCompleted { get; set; }
    }
}
