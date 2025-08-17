using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Infrastructure.DataTransferObjects
{
    public class MatiVerificationResponse
    {
        [JsonPropertyName("documents")]
        public List<object> Documents { get; set; }
        [JsonPropertyName("expired")]
        public bool Expired { get; set; }
        [JsonPropertyName("flow")]
        public Flow Flow { get; set; }
        [JsonPropertyName("identity")]
        public string Identity { get; set; }
        [JsonPropertyName("inputs")]
        public List<Input> Inputs { get; set; }
        [JsonPropertyName("steps")]
        public List<Step> Steps { get; set; }
        [JsonPropertyName("id")]
        public string Id { get; set; }
        [JsonPropertyName("deviceFingerprint")]
        public DeviceFingerprint DeviceFingerprint { get; set; }
        [JsonPropertyName("hasProblem")]
        public bool HasProblem { get; set; }
    }

    public class Flow
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class DeviceFingerprint
    {
        [JsonPropertyName("ua")]
        public string Ua { get; set; }
        [JsonPropertyName("browser")]
        public Browser Browser { get; set; }
        [JsonPropertyName("engine")]
        public Engine Engine { get; set; }
        [JsonPropertyName("os")]
        public Os Os { get; set; }
        [JsonPropertyName("cpu")]
        public Cpu Cpu { get; set; }
        [JsonPropertyName("ip")]
        public string Ip { get; set; }
    }

    public class Browser
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("version")]
        public string Version { get; set; }
        [JsonPropertyName("major")]
        public string Major { get; set; }
    }

    public class Engine
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("version")]
        public string Version { get; set; }
    }

    public class Os
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("version")]
        public string Version { get; set; }
    }

    public class Cpu
    {
        [JsonPropertyName("architecture")]
        public string Architecture { get; set; }
    }

    public class Input
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        [JsonPropertyName("status")]
        public int Status { get; set; }
        [JsonPropertyName("optional")]
        public bool Optional { get; set; }
        [JsonPropertyName("group")]
        public int Group { get; set; }
    }

    public class Step
    {
        [JsonPropertyName("status")]
        public int Status { get; set; }
        [JsonPropertyName("id")]
        public string Id { get; set; }
    }
}
