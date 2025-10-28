using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace IPStackManager.Models
{
    public class IPConfiguration
    {
        [JsonPropertyName("nicName")]
        public required string NICName { get; set; }

        [JsonPropertyName("primaryIP")]
        public required string PrimaryIP { get; set; }

        [JsonPropertyName("subnetMask")]
        public required string SubnetMask { get; set; }

        [JsonPropertyName("cidr")]
        public required int CIDR { get; set; }

        [JsonPropertyName("aliasIPs")]
        public required List<AliasIP> AliasIPs { get; set; }
    }
}