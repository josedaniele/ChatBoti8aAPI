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

        
        public Dictionary<string, string> GetDocumentSections(Stream fileStream, string extension, bool useLayoutMode=false)
        {
            var sections = new Dictionary<string, string>();

            if (extension != ".pdf")
            {
                sections["General"] = GetDocumentText(fileStream, extension, useLayoutMode);
                return sections;
            }

            var sb = new StringBuilder();

            using (var pdf = PdfDocument.Open(fileStream))
            {
                foreach (var page in pdf.GetPages())
                {
                    foreach (var word in page.GetWords())
                    {
                        sb.Append(word.Text).Append(" ");
                    }

                    sb.AppendLine();
                }
            }

            sections["General"] = sb.ToString().Trim();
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
                        var cell = row.Cell(hc.Column);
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
        private string GetDocumentText(Stream fileStream, string extension, bool useLayoutMode = false)
        {
            if (extension == ".pdf")
            {
                return useLayoutMode
                    ? ExtractTextByLayout(fileStream)
                    : ExtractTextFromPdf(fileStream);
            }

            if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".tiff" || extension == ".bmp")
            {
                return ExtractTextWithOcr(fileStream);
            }

            throw new NotSupportedException($"File type '{extension}' is not supported for OCR.");
        }
        private string ExtractTextWithOcr(Stream fileStream, string language = "spa")
        {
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
        private string ExtractTextByLayout(Stream fileStream)
        {
            using var document = PdfDocument.Open(fileStream);
            var sb = new StringBuilder();

            foreach (var page in document.GetPages())
            {
                var words = page.GetWords()
                    .OrderByDescending(w => w.BoundingBox.Top)
                    .ThenBy(w => w.BoundingBox.Left)
                    .ToList();

                const double yTolerance = 3.5;
                var groupedLines = words
                    .GroupBy(w => Math.Round(w.BoundingBox.Top / yTolerance) * yTolerance)
                    .OrderByDescending(g => g.Key);

                foreach (var line in groupedLines)
                {
                    var orderedWords = line
                        .OrderBy(w => w.BoundingBox.Left)
                        .Select(w => w.Text);

                    sb.AppendLine(string.Join(" ", orderedWords));
                }

                sb.AppendLine();
            }

            return sb.ToString().Trim();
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
