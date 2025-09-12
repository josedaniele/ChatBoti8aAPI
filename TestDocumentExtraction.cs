//using ChatBotAcaciaAPI.Services.Interfaces;

//namespace ChatBotAcaciaAPI
//{
//    public class TestDocumentExtraction
//    {
//        private readonly IDocumentProcessorService _processor;
//        private readonly IEmbeddingService _embeddingService;
//        private readonly IQdrantService _qdrantService;

//        public TestDocumentExtraction(
//            IDocumentProcessorService processor,
//            IEmbeddingService embeddingService,
//            IQdrantService qdrantService)
//        {
//            _processor = processor;
//            _embeddingService = embeddingService;
//            _qdrantService = qdrantService;
//        }

//        public async Task RunTestAsync()
//        {
//            string dataFolder = Path.Combine(Directory.GetCurrentDirectory(), "Data");

//            if (!Directory.Exists(dataFolder))
//            {
//                Console.WriteLine("No se encontró la carpeta Data. Creala y pon tus archivos ahí.");
//                return;
//            }

//            string[] allowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png", ".bmp", ".tiff" };

//            string[] files = Directory
//                .EnumerateFiles(dataFolder)
//                .Where(f => allowedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
//                .ToArray();

//            if (files.Length == 0)
//            {
//                Console.WriteLine("No se encontraron archivos en Data.");
//                return;
//            }

//            foreach (var filePath in files)
//            {
//                Console.WriteLine($"Procesando: {Path.GetFileName(filePath)}");
//                try
//                {
//                    // 1. Extraer texto
//                    string text = _processor.GetDocumentText(filePath);

//                    if (string.IsNullOrEmpty(text))
//                    {
//                        Console.WriteLine("No se extrajo texto.");
//                        continue;
//                    }

//                    // 2. Generar embeddings
//                    var embeddings = await _embeddingService.GenerateEmbeddingsForChunksAsync(text);

//                    // Crear colección (si no existe)
//                    await _qdrantService.CreateCollectionAsync(embeddings[0].Length);

//                    // 3. Insertar embeddings en Qdrant
//                    int chunkIndex = 0;
//                    foreach (var vector in embeddings)
//                    {
//                        string id = Guid.NewGuid().ToString();

//                        var metadata = new Dictionary<string, object>
//                        {
//                            { "fileName", Path.GetFileName(filePath) },
//                            { "chunkIndex", chunkIndex },
//                            { "textSnippet", text.Substring(
//                                chunkIndex * 1000,
//                                Math.Min(200, text.Length - chunkIndex * 1000)) }
//                        };


//                        await _qdrantService.InsertEmbeddingAsync(id, vector, metadata);
//                        chunkIndex++;
//                    }

//                    Console.WriteLine($"Se almacenaron {embeddings.Count} embeddings en Qdrant para {Path.GetFileName(filePath)}");

//                    // 4. Verificar con búsqueda
//                    var searchResults = await _qdrantService.SearchAsync(embeddings[0], topK: 3);

//                    Console.WriteLine("Verificación - Resultados similares:");
//                    foreach (var result in searchResults)
//                    {
//                        Console.WriteLine($"ID: {result.Id}, Score: {result.Score}");
//                        if (result.Payload.TryGetValue("fileName", out var fn))
//                        {
//                            Console.WriteLine($"  fileName: {fn.StringValue}");
//                        }
//                        if (result.Payload.TryGetValue("chunkIndex", out var ci))
//                        {
//                            Console.WriteLine($"  chunkIndex: {ci.IntegerValue}");
//                        }
//                    }
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"Error al procesar: {ex.Message}");
//                }

//                Console.WriteLine("------------------------------------------------\n");
//            }

//            Console.WriteLine("Test completado.");
//        }
//    }
//}
