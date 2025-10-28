using System.Text.Json.Serialization;

namespace IPStackManager.Models
{
    public class AliasIP
    {
        [JsonPropertyName("ipAddress")]
        public required string IPAddress { get; set; }

        [JsonPropertyName("subnetMask")]
        public required string SubnetMask { get; set; }

        [JsonPropertyName("cidr")]
        public required int CIDR { get; set; }

        [JsonPropertyName("skipAsSource")]
        public required bool SkipAsSource { get; set; }
    }
}