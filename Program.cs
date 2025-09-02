//using ChatBotBahiaAPI.Services.Implemantions;
//using ChatBotBahiaAPI.Services.Interfaces;
using ChatBotBahiaAPI;

class Program
{
    static void Main()
    {
        // Llamamos al test de extracción de PDFs
        TestDocumentExtraction.RunTest();

        // Aquí podés continuar con tu flujo normal del chatbot u otros servicios
        Console.WriteLine("Flujo principal sigue funcionando...");
    }
}
//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//builder.Services.AddSingleton<IAIService, AIService>();
//builder.Services.AddSingleton<IDocumentProcessorService, DocumentProcessorService>();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();
