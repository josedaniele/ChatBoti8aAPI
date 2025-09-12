using ChatBotAcaciaAPI.Services.Interfaces;
using System.Text;
using Tesseract;
using UglyToad.PdfPig;


namespace ChatBotAcaciaAPI.Services.Implementations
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
        public Dictionary<string, string> GetDocumentSections(string filePath)
        {
            var sections = new Dictionary<string, string>();

            if (Path.GetExtension(filePath).ToLower() != ".pdf")
            {
                sections["General"] = GetDocumentText(filePath);
                return sections;
            }

            string currentSection = "General";
            var sb = new StringBuilder();
            var titleBuffer = new List<string>();

            using (var pdf = PdfDocument.Open(filePath))
            {
                foreach (var page in pdf.GetPages())
                {
                    foreach (var word in page.GetWords())
                    {

                        bool isBold = word.FontName.ToLower().Contains("bold");
                        //|| word.Letters > 12;

                        if (isBold)
                        {
                            // Acumulo palabra en negrita como parte del título
                            titleBuffer.Add(word.Text.Trim());
                        }
                        else
                        {
                            // Si había título acumulado, lo cierro y creo nueva sección
                            if (titleBuffer.Count > 0)
                            {
                                if (sb.Length > 0)
                                {
                                    sections[currentSection] = sb.ToString();
                                    sb.Clear();
                                }

                                currentSection = string.Join(" ", titleBuffer);
                                titleBuffer.Clear();
                            }

                            sb.Append(word.Text).Append(" ");
                        }
                    }
                }
            }

            if (sb.Length > 0)
                sections[currentSection] = sb.ToString();

            return sections;
        }




    }

}
