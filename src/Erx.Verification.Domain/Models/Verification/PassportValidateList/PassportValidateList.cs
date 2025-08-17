using Erx.Verification.Domain.Attributes;
using Erx.Verification.Domain.Enums;
using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.PassportValidateList
{
    [ContainerName("passport-validate-list")]
    public class PassportValidateList : IBaseModel
    {
        public string Id { get; set; }
        public DateTime? CompareDate { get; set; }
        public int FuzzyRatio { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public PassportValidateType PassportValidateType { get; set; }
        public PassportValidateUnit SourcePassport { get; set; }
        public PassportValidateUnit TargetPassport { get; set; }

    }
}
