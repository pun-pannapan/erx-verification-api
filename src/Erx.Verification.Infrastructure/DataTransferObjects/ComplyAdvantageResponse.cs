using System.Text.Json.Serialization;

namespace Erx.Verification.Infrastructure.DataTransferObjects
{
    internal class ComplyAdvantageResponse<T> where T : class, new()
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("code")]
        public int Code { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("content")]
        public T Content { get; set; }
    }

    internal class ComplyAdvantageResponseContent
    {
        [JsonPropertyName("data")]
        public Data Data { get; set; }
    }

    internal class Data
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("ref")]
        public string Ref { get; set; }
        [JsonPropertyName("searcher_id")]
        public int SearcherId { get; set; }
        [JsonPropertyName("assignee_id")]
        public int AssigneeId { get; set; }
        [JsonPropertyName("filters")]
        public Filters Filters { get; set; }
        [JsonPropertyName("match_status")]
        public string MatchStatus { get; set; }
        [JsonPropertyName("risk_level")]
        public string RiskLevel { get; set; }
        [JsonPropertyName("search_term")]
        public string SearchTerm { get; set; }
        [JsonPropertyName("submitted_term")]
        public string SubmittedTerm { get; set; }
        [JsonPropertyName("client_ref")]
        public string ClientRef { get; set; }
        [JsonPropertyName("total_hits")]
        public int TotalHits { get; set; }
        [JsonPropertyName("updated_at")]
        public string UpdatedAt { get; set; }
        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }
        [JsonPropertyName("tags")]
        public object[] Tags { get; set; }
        [JsonPropertyName("blacklist_filters")]
        public BlacklistFilters BlacklistFilters { get; set; }
        [JsonPropertyName("total_blacklist_hits")]
        public int TotalBlacklistHits { get; set; }
        [JsonPropertyName("limit")]
        public int Limit { get; set; }
        [JsonPropertyName("offset")]
        public int Offset { get; set; }
        [JsonPropertyName("searcher")]
        public Operator Searcher { get; set; }
        [JsonPropertyName("assignee")]
        public Operator Assignee { get; set; }
    }

    internal class Filters
    {
        [JsonPropertyName("country_codes")]
        public object[] CountryCodes { get; set; }
        [JsonPropertyName("remove_deceased")]
        public int RemoveDeceased { get; set; }
        [JsonPropertyName("types")]
        public object[] Types { get; set; }
        [JsonPropertyName("exact_match")]
        public bool ExactMatch { get; set; }
        [JsonPropertyName("fuzziness")]
        public float Fuzziness { get; set; }
    }

    internal class BlacklistFilters
    {
        [JsonPropertyName("blacklist_ids")]
        public object[] BlacklistIds { get; set; }
    }

    internal class Operator
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("email")]
        public string Email { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("phone")]
        public string Phone { get; set; }
        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }
    }
}
