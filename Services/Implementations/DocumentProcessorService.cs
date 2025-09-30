using ChatBoti8aAPI.Services.Interfaces;
using ClosedXML.Excel;
using System.Text;
using System.Text.RegularExpressions;
using Tesseract;
using UglyToad.PdfPig;


namespace ChatBoti8aAPI.Services.Implementations
{
    public class DocumentProcessorService : IDocumentProcessorService
    {
        public string ExtractTextFromPdf(Stream fileStream)
        {
            using (var document = PdfDocument.Open(fileStream))
            {
                var text = string.Join(" ", document.GetPages().Select(p => p.Text));
                return string.IsNullOrWhiteSpace(text) ? null : text;
            }
        }

        public string ExtractTextWithOcr(Stream fileStream, string language = "spa")
        {
            Console.WriteLine("Starting OCR processing...");

            var tessDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");
            Environment.SetEnvironmentVariable("TESSDATA_PREFIX", tessDataPath);

            var tempPath = Path.GetTempFileName();
            using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
            {
                fileStream.CopyTo(fs);
            }

            using (var engine = new TesseractEngine(tessDataPath, language, EngineMode.Default))
            using (var img = Pix.LoadFromFile(tempPath))
            using (var page = engine.Process(img))
            {
                File.Delete(tempPath);
                return page.GetText();
            }
        }

        public string GetDocumentText(Stream fileStream, string extension)
        {
            if (extension == ".pdf")
            {
                var text = ExtractTextFromPdf(fileStream);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text;
                }

                Console.WriteLine("No text found in PDF, OCR skipped for PDFs.");
                return null;
            }

            if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".tiff" || extension == ".bmp")
            {
                Console.WriteLine("Processing image with OCR...");
                return ExtractTextWithOcr(fileStream);
            }

            throw new NotSupportedException($"File type '{extension}' is not supported for OCR.");
        }
        public Dictionary<string, string> GetDocumentSections(Stream fileStream, string extension)
        {
            var sections = new Dictionary<string, string>();

            if (extension != ".pdf")
            {
                sections["General"] = GetDocumentText(fileStream, extension);
                return sections;
            }

            string currentSection = "General";
            var sb = new StringBuilder();
            var titleBuffer = new List<string>();

            using (var pdf = PdfDocument.Open(fileStream))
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
            {
                sections[currentSection] = sb.ToString();
            }

            return sections;
        }
        public Dictionary<string, List<string>> GetExcelSections(Stream fileStream)
        {
            var sections = new Dictionary<string, List<string>>();
            
            fileStream.Position = 0;
            using var workbook = new XLWorkbook(fileStream);

            foreach (var worksheet in workbook.Worksheets)
            {
                var rows = worksheet.RowsUsed()?.ToList();
                if (rows == null || !rows.Any()) continue;

                var rowsAsChunks = new List<string>();

                var headerCells = rows[0]
                    .CellsUsed()
                    .Select(c => new {
                        Column = c.Address.ColumnNumber,
                        Header = CleanHeader(c.GetString())
                    })
                    .ToList();

                if (!headerCells.Any()) continue;

                foreach (var row in rows.Skip(1))
                {

                    var sb = new StringBuilder();

                    foreach (var hc in headerCells)
                    {
                        var cell = row.Cell(hc.Column); // acceso por número de columna
                        string value = "";

                        if (cell != null && !cell.IsEmpty())
                        {
                            value = cell.GetString().Trim();
                        }

                        sb.Append(hc.Header).Append(": ").Append(value).Append(" | ");
                    }

                    var rowText = sb.ToString().Trim().TrimEnd('|').Trim();
                    if (!string.IsNullOrEmpty(rowText))
                    {
                        rowsAsChunks.Add(rowText);
                    }

                }

                sections[worksheet.Name] = rowsAsChunks;
            }

            return sections;
        }
        private string CleanHeader(string header)
        {
            if (string.IsNullOrWhiteSpace(header)) return "Column";
            var h = header.Trim();
            h = h.Replace(":", "").Replace("|", "").Replace("\n", " ").Replace("\r", " ");
            return Regex.Replace(h, @"\s+", " ");
        }



    }

}
