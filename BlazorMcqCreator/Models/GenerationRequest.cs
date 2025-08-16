namespace BlazorMcqCreator.Models
{
    public class GenerationRequest
    {
        public string Text { get; set; } = string.Empty;
        public int Number { get; set; }
        public string Tone { get; set; } = string.Empty;
        public string ResponseJson { get; set; } = string.Empty;
    }
}
