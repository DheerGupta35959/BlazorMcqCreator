using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;

namespace BlazorMcqCreator.Models
{
    public class FormModel
    {
        [Required(ErrorMessage = "Please upload a file")]
        public IBrowserFile? UploadedFile { get; set; }

        [Required(ErrorMessage = "Number of MCQs is required")]
        [Range(3, 50, ErrorMessage = "Number of MCQs must be between 3 and 50")]
        public int McqCount { get; set; } = 5;

        [Required(ErrorMessage = "Tone is required")]
        public string Tone { get; set; } = "Simple";

        public static List<string> AvailableTones { get; } = new List<string>
        {
            "Simple",
            "Formal",
            "Casual",
            "Academic",
            "Friendly",
            "Professional",
            "Creative",
            "Humorous",
            "Serious",
            "Encouraging"
        };
    }
}
