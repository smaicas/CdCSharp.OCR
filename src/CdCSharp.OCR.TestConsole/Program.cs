using CdCSharp.OCR.Interfaces;
using CdCSharp.OCR.Models;
using CdCSharp.OCR.Services;

Console.WriteLine("=== CdCSharp.OCR Test Console ===\n");

string testImagePath = Path.Combine(AppContext.BaseDirectory, "test-images", "sample.png");

if (!File.Exists(testImagePath))
{
    Console.WriteLine($"❌ Imagen de prueba no encontrada: {testImagePath}");
    Console.WriteLine("Por favor, coloca una imagen en la carpeta test-images/");
    Console.ReadKey();
    return;
}

IOcrService ocrService = new OcrService();

Console.WriteLine("Probando con preprocesado DEFAULT (Inglés)...");
OcrResult result1 = await ocrService.ProcessAsync(
    testImagePath,
    OcrLanguage.English,
    PreprocessingOptions.Default);

PrintResult(result1);

Console.WriteLine("\n" + new string('-', 50) + "\n");

Console.WriteLine("Probando con preprocesado AGRESIVO (Español)...");
OcrResult result2 = await ocrService.ProcessAsync(
    testImagePath,
    OcrLanguage.Spanish,
    PreprocessingOptions.Aggressive);

PrintResult(result2);

Console.WriteLine("\n" + new string('-', 50) + "\n");

Console.WriteLine("Probando SIN preprocesado (Inglés + Español)...");
OcrResult result3 = await ocrService.ProcessAsync(
    testImagePath,
    OcrLanguage.EnglishAndSpanish,
    PreprocessingOptions.None);

PrintResult(result3);

Console.WriteLine("\nPresiona cualquier tecla para salir...");
Console.ReadKey();

void PrintResult(OcrResult result)
{
    Console.WriteLine($"\n✓ Éxito: {result.Success}");
    Console.WriteLine($"✓ Idioma: {result.Language}");
    Console.WriteLine($"✓ Preprocesado: {result.PreprocessingApplied}");
    Console.WriteLine($"✓ Confianza: {result.Confidence:P2}");
    Console.WriteLine($"✓ Tiempo: {result.ProcessingTime.TotalMilliseconds:F2}ms");

    if (result.Success)
    {
        Console.WriteLine($"\n--- TEXTO EXTRAÍDO ---");
        Console.WriteLine(result.Text);

        Console.WriteLine($"\n--- METADATA ---");
        foreach (KeyValuePair<string, object> kvp in result.Metadata)
        {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }
    }
    else
    {
        Console.WriteLine($"\n❌ Error: {result.ErrorMessage}");
    }
}