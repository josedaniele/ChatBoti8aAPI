using UglyToad.PdfPig;
using Tesseract;
using ChatBotAcaciaAPI.Services.Interfaces;


namespace ChatBotAcaciaAPI.Services.Implemantions
{
    public class DocumentProcessorService : IDocumentProcessorService
    {
        public string ExtractTextFromPdf(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            using (var document = PdfDocument.Open(filePath))
            {
                var text = string.Join(" ", document.GetPages().Select(p => p.Text));
                return string.IsNullOrWhiteSpace(text) ? null : text;
            }
        }

        public string ExtractTextWithOcr(string filePath, string language = "spa")
        {
            Console.WriteLine("Starting OCR processing...");
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var tessDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");
            Environment.SetEnvironmentVariable("TESSDATA_PREFIX", tessDataPath);

            using (var engine = new TesseractEngine(tessDataPath, language, EngineMode.Default))
            using (var img = Pix.LoadFromFile(filePath))
            using (var page = engine.Process(img))
            {
                return page.GetText();
            }
        }

        public string GetDocumentText(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");
            Console.WriteLine($"Full path: {filePath}");

            var extension = Path.GetExtension(filePath).ToLower();
            Console.WriteLine($"File extension: {extension}");

            if (extension == ".pdf")
            {
                var text = ExtractTextFromPdf(filePath);
                if (!string.IsNullOrWhiteSpace(text))
                    return text;

                Console.WriteLine("No text found in PDF, OCR skipped for PDFs.");
                return null;
            }

            if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".tiff" || extension == ".bmp")
            {
                Console.WriteLine("Processing image with OCR...");
                return ExtractTextWithOcr(filePath);
            }

            throw new NotSupportedException($"File type '{extension}' is not supported for OCR.");
        }

    }

}
