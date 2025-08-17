using Newtonsoft.Json;

namespace Erx.Verification.Domain.Models.Verification.MasterData
{
    public class NationalityMasterData : MasterData
    {
        public bool IsAllowed { get; set; }
        public string Iso2 { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        [JsonIgnore]
        public bool IsThai => Id == "362c60b8edd44485ab39c68ab4ba9994";

        [System.Text.Json.Serialization.JsonIgnore]
        [JsonIgnore]
        public bool IsAmerican => Id == "c0c8a5e0ea8a4990b75fe2f313937cf5";
    }
}
