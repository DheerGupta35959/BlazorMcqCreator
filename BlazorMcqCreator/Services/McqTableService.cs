using BlazorMcqCreator.Models;
using System.Text.Json;

namespace BlazorMcqCreator.Services
{
    public static class McqTableService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static List<McqTableData>? GetTableData(string quizJson)
        {
            try
            {
                var quizDict = JsonSerializer.Deserialize<Dictionary<string, McqQuestion>>(quizJson, JsonOptions);
                if (quizDict == null) return null;

                var tableData = new List<McqTableData>();

                foreach (var kvp in quizDict)
                {
                    var question = kvp.Value;
                    var choices = string.Join(" | ", new[]
                    {
                        $"a: {question.Options.A}",
                        $"b: {question.Options.B}",
                        $"c: {question.Options.C}",
                        $"d: {question.Options.D}"
                    });

                    tableData.Add(new McqTableData
                    {
                        MCQ = question.Question,
                        Choices = choices,
                        Correct = question.Correct
                    });
                }

                return tableData;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing quiz data: {ex.Message}");
                return null;
            }
        }

        public static string GetResponseJsonTemplate()
        {
            var template = new Dictionary<string, McqQuestion>
            {
                ["1"] = new()
                {
                    No = "1",
                    Question = "multiple choice question",
                    Options = new()
                    {
                        A = "choice here",
                        B = "choice here",
                        C = "choice here",
                        D = "choice here"
                    },
                    Correct = "correct answer"
                },
                ["2"] = new()
                {
                    No = "2",
                    Question = "multiple choice question",
                    Options = new()
                    {
                        A = "choice here",
                        B = "choice here",
                        C = "choice here",
                        D = "choice here"
                    },
                    Correct = "correct answer"
                },
                ["3"] = new()
                {
                    No = "3",
                    Question = "multiple choice question",
                    Options = new()
                    {
                        A = "choice here",
                        B = "choice here",
                        C = "choice here",
                        D = "choice here"
                    },
                    Correct = "correct answer"
                }
            };

            return JsonSerializer.Serialize(template, new JsonSerializerOptions { WriteIndented = true });
        }
    }
}
