using ChatBotBahiaAPI.Services.Implemantions;

namespace ChatBotBahiaAPI
{
    public class TestDocumentExtraction
    {
        public static void RunTest()
        {
            var processor = new DocumentProcessorService();

            // Carpeta donde pondrás los PDFs de prueba
            string dataFolder = Path.Combine(Directory.GetCurrentDirectory(), "Data");

            if (!Directory.Exists(dataFolder))
            {
                Console.WriteLine("No se encontró la carpeta Data. Creala y pon tus archivos ahí.");
                return;
            }

            // Buscamos todos los PDFs en la carpeta
            string[] allowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png", ".bmp", ".tiff" };

            string[] files = Directory
                .EnumerateFiles(dataFolder)
                .Where(f => allowedExtensions.Contains(
                    Path.GetExtension(f).ToLowerInvariant()
                ))
                .ToArray();

            if (files.Length == 0)
            {
                Console.WriteLine("No se encontraron archivos PDF en Data.");
                return;
            }

            foreach (var filePath in files)
            {
                Console.WriteLine($"Procesando: {Path.GetFileName(filePath)}");
                try
                {
                    string text = processor.GetDocumentText(filePath);

                    if (string.IsNullOrEmpty(text))
                    {
                        Console.WriteLine("No se extrajo texto.");
                    }
                    else
                    {
                        // Mostramos solo los primeros 500 caracteres
                        Console.WriteLine("Texto extraído:");
                        Console.WriteLine(text.Substring(0, Math.Min(1000, text.Length)) + "...");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al procesar: {ex.Message}");
                }

                Console.WriteLine("------------------------------------------------\n");
            }

            Console.WriteLine("Test completado.");
        }
    }
}
