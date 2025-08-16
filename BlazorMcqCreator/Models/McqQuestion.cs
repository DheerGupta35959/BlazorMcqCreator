using System.Text.Json.Serialization;

namespace BlazorMcqCreator.Models
{
    public class McqQuestion
    {
        [JsonPropertyName("no")]
        public string No { get; set; } = string.Empty;

        [JsonPropertyName("mcq")]
        public string Question { get; set; } = string.Empty;

        [JsonPropertyName("options")]
        public McqOption Options { get; set; } = new();

        [JsonPropertyName("correct")]
        public string Correct { get; set; } = string.Empty;
    }
}
