using BlazorMcqCreator.Models;
using BlazorMcqCreator.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace BlazorMcqCreator.Components.Pages
{
    public partial class Home : ComponentBase
    {
        [Inject] private IOllamaService OllamaService { get; set; } = default!;
        [Inject] private IFileParserService FileParserService { get; set; } = default!;

        private FormModel formModel = new();
        private bool isLoading = false;
        private string errorMessage = string.Empty;
        private List<McqTableData>? mcqTableData;
        private string reviewText = string.Empty;

        private void HandleFileSelected(InputFileChangeEventArgs e)
        {
            formModel.UploadedFile = e.File;
            errorMessage = string.Empty;
        }

        private async Task HandleSubmit()
        {
            if (formModel.UploadedFile == null) return;

            isLoading = true;
            errorMessage = string.Empty;
            mcqTableData = null;
            reviewText = string.Empty;

            try
            {
                // Parse the uploaded file
                using var stream = formModel.UploadedFile.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024); // 10MB limit
                var fileText = await FileParserService.ParseFileAsync(stream, formModel.UploadedFile.Name);

                if (string.IsNullOrWhiteSpace(fileText))
                {
                    errorMessage = "The uploaded file appears to be empty or could not be read.";
                    return;
                }

                // Generate MCQs
                var request = new GenerationRequest
                {
                    Text = fileText,
                    Number = formModel.McqCount,
                    Tone = formModel.Tone,
                    ResponseJson = McqTableService.GetResponseJsonTemplate()
                };

                var response = await OllamaService.GenerateMcqsAsync(request);

                // Process the quiz response
                if (!string.IsNullOrEmpty(response.Quiz))
                {
                    try
                    {
                        mcqTableData = McqTableService.GetTableData(response.Quiz);
                        if (mcqTableData == null)
                        {
                            errorMessage = "Error parsing the generated quiz data. The response format is invalid.";
                            Console.WriteLine($"Quiz response that failed to parse: {response.Quiz}");
                        }
                    }
                    catch (Exception parseEx)
                    {
                        errorMessage = $"Error parsing quiz data: {parseEx.Message}";
                        Console.WriteLine($"Quiz parsing error: {parseEx}");
                        Console.WriteLine($"Quiz response that caused error: {response.Quiz}");
                    }
                }
                else
                {
                    errorMessage = "No quiz data was generated.";
                }

                reviewText = response.Review;
            }
            catch (Exception ex)
            {
                errorMessage = $"An error occurred: {ex.Message}";
                Console.WriteLine($"Error: {ex}");
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

    }
}
