using Newtonsoft.Json;

namespace Erx.Verification.Domain.Models.Verification.MasterData
{
    public class CountryMasterData : MasterData
    {
        public string CountryShortName { get; set; }
        public bool IsAllowed { get; set; }
        public bool IsRiskLevel3 { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        [JsonIgnore]
        public bool IsThailand => Id == "64cedf6b39ed4c19a99397ae3abd3b21";
    }
}
