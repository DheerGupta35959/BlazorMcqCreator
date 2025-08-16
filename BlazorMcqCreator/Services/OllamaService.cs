using BlazorMcqCreator.Models;
using System.Text.Json;
using System.Text;

namespace BlazorMcqCreator.Services
{
    public class OllamaService : IOllamaService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _ollamaUrl;
        private readonly string _modelName;
        private readonly ILogger<OllamaService> _logger;

        public OllamaService(HttpClient httpClient, IConfiguration configuration, ILogger<OllamaService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _ollamaUrl = _configuration["Ollama:Url"] ?? "http://localhost:11434";
            _modelName = _configuration["Ollama:Model"] ?? "llama2";
        }

        public async Task<GenerationResponse> GenerateMcqsAsync(GenerationRequest request)
        {
            try
            {
                _logger.LogInformation("Starting MCQ generation for {Model} model", _modelName);

                // First chain: Generate MCQs with strict JSON formatting
                var quizPrompt = $@"You are an expert MCQ maker. Given the text below, create exactly {request.Number} multiple choice questions in {request.Tone} tone.

IMPORTANT: You must respond with ONLY valid JSON in the exact format shown below. Do not include any explanatory text, introductions, or other content before or after the JSON.

Text: {request.Text}

Required JSON format (respond with ONLY this JSON structure):
{request.ResponseJson}

Remember: Return ONLY the JSON object, no other text.";

                var quizResponse = await CallOllamaAsync(quizPrompt, "MCQ generation");

                // Extract JSON from the response if it contains extra text
                var extractedQuizJson = ExtractJsonFromResponse(quizResponse, "MCQ generation");

                // Second chain: Evaluate and review
                var reviewPrompt = $@"You are an expert english grammarian and writer. Given a Multiple Choice Quiz in {request.Tone} tone.
You need to evaluate the complexity of the question and give a complete analysis of the quiz if the students
will be able to understand the questions and answer them. Only use at max 50 words for complexity analysis. 
if the quiz is not at par with the cognitive and analytical abilities of the students,
update the quiz questions which needs to be changed and change the tone such that it perfectly fits the student abilities

Quiz_MCQs:
{extractedQuizJson}

Critique from an expert English Writer of the above quiz:";

                var reviewResponse = await CallOllamaAsync(reviewPrompt, "Review generation");

                _logger.LogInformation("Successfully generated MCQs and review");

                return new GenerationResponse
                {
                    Quiz = extractedQuizJson,
                    Review = reviewResponse
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating MCQs");
                throw new ApplicationException($"Error generating MCQs: {ex.Message}", ex);
            }
        }

        private async Task<string> CallOllamaAsync(string prompt, string operationName)
        {
            var maxRetries = _configuration.GetValue<int>("Ollama:MaxRetries", 2);
            var retryDelaySeconds = _configuration.GetValue<int>("Ollama:RetryDelaySeconds", 2);
            var requestTimeoutMinutes = _configuration.GetValue<int>("Ollama:RequestTimeoutMinutes", 8);
            var temperature = _configuration.GetValue<double>("Ollama:Temperature", 0.0);
            var maxTokens = _configuration.GetValue<int>("Ollama:MaxTokens", 4000);
            var systemPrompt = _configuration["Ollama:SystemPrompt"] ?? "You are a precise AI assistant that always responds with valid JSON when requested.";

            var retryCount = 0;

            while (retryCount <= maxRetries)
            {
                try
                {
                    _logger.LogInformation("Calling Ollama for {Operation} (attempt {Attempt})", operationName, retryCount + 1);

                    var requestBody = new
                    {
                        model = _modelName,
                        prompt = $"{systemPrompt}\n\n{prompt}",
                        stream = false,
                        options = new
                        {
                            temperature = temperature,
                            num_predict = maxTokens
                        }
                    };

                    var json = JsonSerializer.Serialize(requestBody);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    using var cts = new CancellationTokenSource();
                    cts.CancelAfter(TimeSpan.FromMinutes(requestTimeoutMinutes));

                    var response = await _httpClient.PostAsync($"{_ollamaUrl}/api/generate", content, cts.Token);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        _logger.LogWarning("Ollama API returned error: {StatusCode}, {ErrorContent}", response.StatusCode, errorContent);
                        throw new HttpRequestException($"Ollama API call failed: {response.StatusCode}, {errorContent}");
                    }

                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<JsonElement>(responseContent);

                    var responseText = result.GetProperty("response").GetString() ?? string.Empty;

                    if (string.IsNullOrWhiteSpace(responseText))
                    {
                        throw new ApplicationException("Ollama returned empty response");
                    }

                    _logger.LogInformation("Successfully completed {Operation}", operationName);
                    return responseText;
                }
                catch (OperationCanceledException) when (retryCount < maxRetries)
                {
                    retryCount++;
                    var delaySeconds = retryDelaySeconds * retryCount;
                    _logger.LogWarning("Request timed out for {Operation}, retrying in {Delay} seconds... (attempt {Attempt})", operationName, delaySeconds, retryCount + 1);
                    await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                }
                catch (HttpRequestException) when (retryCount < maxRetries)
                {
                    retryCount++;
                    var delaySeconds = retryDelaySeconds * retryCount;
                    _logger.LogWarning("HTTP request failed for {Operation}, retrying in {Delay} seconds... (attempt {Attempt})", operationName, delaySeconds, retryCount + 1);
                    await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                }
                catch (Exception) when (retryCount < maxRetries)
                {
                    retryCount++;
                    var delaySeconds = retryDelaySeconds * retryCount;
                    _logger.LogWarning("Unexpected error for {Operation}, retrying in {Delay} seconds... (attempt {Attempt})", operationName, delaySeconds, retryCount + 1);
                    await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                }
            }

            throw new ApplicationException($"Failed to complete {operationName} after {maxRetries + 1} attempts");
        }

        private string ExtractJsonFromResponse(string response, string operationName)
        {
            try
            {
                // First, try to parse the response as-is
                if (IsValidJson(response))
                {
                    _logger.LogInformation("{Operation}: Response is valid JSON", operationName);
                    return response;
                }

                // If not valid JSON, try to extract JSON from the response
                var jsonStart = response.IndexOf('{');
                var jsonEnd = response.LastIndexOf('}');

                if (jsonStart >= 0 && jsonEnd > jsonStart)
                {
                    var extractedJson = response.Substring(jsonStart, jsonEnd - jsonStart + 1);
                    if (IsValidJson(extractedJson))
                    {
                        _logger.LogInformation("{Operation}: Successfully extracted JSON from response", operationName);
                        return extractedJson;
                    }
                }

                // If still no valid JSON, try to find JSON-like content
                var lines = response.Split('\n');
                var jsonLines = new List<string>();
                var inJson = false;

                foreach (var line in lines)
                {
                    var trimmedLine = line.Trim();
                    if (trimmedLine.StartsWith('{') || trimmedLine.StartsWith('"') || trimmedLine.Contains(':'))
                    {
                        inJson = true;
                    }

                    if (inJson)
                    {
                        jsonLines.Add(line);
                    }

                    if (trimmedLine.EndsWith('}') && inJson)
                    {
                        break;
                    }
                }

                if (jsonLines.Any())
                {
                    var reconstructedJson = string.Join("\n", jsonLines);
                    if (IsValidJson(reconstructedJson))
                    {
                        _logger.LogInformation("{Operation}: Successfully reconstructed JSON from response", operationName);
                        return reconstructedJson;
                    }
                }

                _logger.LogWarning("{Operation}: Could not extract valid JSON from response: {Response}", operationName, response);
                throw new ApplicationException($"Failed to extract valid JSON from {operationName} response");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting JSON from {Operation} response", operationName);
                throw new ApplicationException($"Error extracting JSON from {operationName}: {ex.Message}", ex);
            }
        }

        private bool IsValidJson(string text)
        {
            try
            {
                JsonDocument.Parse(text);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
