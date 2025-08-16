using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using System.Text;

namespace BlazorMcqCreator.Services
{
    public class FileParserService : IFileParserService
    {
        public async Task<string> ParseFileAsync(Stream fileStream, string fileName)
        {
            try
            {
                if (fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    return await ParsePdfAsync(fileStream);
                }
                else if (fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    return await ParseTextAsync(fileStream);
                }
                else
                {
                    throw new NotSupportedException("Unsupported file format. Only PDF and TXT files are supported.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error parsing file: {ex.Message}", ex);
            }
        }

        private async Task<string> ParsePdfAsync(Stream fileStream)
        {
            try
            {
                // Convert BrowserFileStream to byte array to avoid synchronous read issues
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await fileStream.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }

                // Create a new MemoryStream from the byte array for iText
                using var pdfStream = new MemoryStream(fileBytes);
                using var pdfDoc = new PdfDocument(new PdfReader(pdfStream));
                var text = new StringBuilder();

                for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                {
                    var page = pdfDoc.GetPage(i);
                    var pageText = PdfTextExtractor.GetTextFromPage(page, new SimpleTextExtractionStrategy());
                    text.Append(pageText);
                }

                return text.ToString();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error reading the PDF file.", ex);
            }
        }

        private async Task<string> ParseTextAsync(Stream fileStream)
        {
            using var reader = new StreamReader(fileStream);
            return await reader.ReadToEndAsync();
        }
    }
}
