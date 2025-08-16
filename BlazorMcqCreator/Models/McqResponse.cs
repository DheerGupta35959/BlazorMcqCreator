namespace BlazorMcqCreator.Models
{
    public class McqResponse
    {
        public Dictionary<string, McqQuestion> Questions { get; set; } = new();
    }

}
