using System.Text.Json.Serialization;

namespace BlazorMcqCreator.Models
{
    public class McqOption
    {
        [JsonPropertyName("a")]
        public string A { get; set; } = string.Empty;

        [JsonPropertyName("b")]
        public string B { get; set; } = string.Empty;

        [JsonPropertyName("c")]
        public string C { get; set; } = string.Empty;

        [JsonPropertyName("d")]
        public string D { get; set; } = string.Empty;
    }
}
