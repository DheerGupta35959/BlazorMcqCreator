using BlazorMcqCreator.Models;

namespace BlazorMcqCreator.Services
{
    public interface IOllamaService
    {
        Task<GenerationResponse> GenerateMcqsAsync(GenerationRequest request);
    }
}
