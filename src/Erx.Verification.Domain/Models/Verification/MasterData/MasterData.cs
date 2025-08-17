using Erx.Verification.Domain.Attributes;
using Erx.Verification.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.MasterData
{
    [ContainerName("master-data")]
    public class MasterData : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public MasterDataType Type { get; set; }
        public string English { get; set; }
        public string Thai { get; set; }
        public string Code { get; set; }
        public List<string> ParentIds { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
