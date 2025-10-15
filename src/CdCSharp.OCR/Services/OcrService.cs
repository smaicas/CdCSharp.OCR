using CdCSharp.OCR.Exceptions;
using CdCSharp.OCR.Interfaces;
using CdCSharp.OCR.Models;
using System.Diagnostics;
using System.Reflection;
using Tesseract;

namespace CdCSharp.OCR.Services;
public class OcrService : IOcrService
{
    private readonly string _tessDataPath;
    private readonly ImagePreprocessor _preprocessor;

    public OcrService() : this(GetDefaultTessDataPath())
    {
    }

    public OcrService(string tessDataPath)
    {
        if (string.IsNullOrWhiteSpace(tessDataPath))
        {
            throw new ArgumentException("Tesseract data path cannot be null or empty", nameof(tessDataPath));
        }

        if (!Directory.Exists(tessDataPath))
        {
            throw new DirectoryNotFoundException($"Tesseract data path not found: {tessDataPath}");
        }

        _tessDataPath = tessDataPath;
        _preprocessor = new ImagePreprocessor();
    }

    private static string GetDefaultTessDataPath()
    {
        string? assemblyLocation = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        if (string.IsNullOrEmpty(assemblyLocation))
        {
            throw new OcrException("Could not determine assembly location");
        }

        string tessDataPath = Path.Combine(assemblyLocation, "tessdata");

        if (!Directory.Exists(tessDataPath))
        {
            throw new DirectoryNotFoundException(
                $"Default tessdata folder not found at: {tessDataPath}. " +
                "Please ensure tessdata files are included in the build output.");
        }

        return tessDataPath;
    }

    public async Task<OcrResult> ProcessAsync(string imagePath, OcrLanguage language = OcrLanguage.English, PreprocessingOptions? options = null)
    {
        if (!File.Exists(imagePath))
        {
            throw new FileNotFoundException("Image file not found", imagePath);
        }

        using FileStream fs = File.OpenRead(imagePath);
        return await ProcessAsync(fs, language, options);
    }

    public async Task<OcrResult> ProcessAsync(Stream imageStream, OcrLanguage language = OcrLanguage.English, PreprocessingOptions? options = null)
    {
        byte[] imageData = await ReadStreamAsync(imageStream);
        return await ProcessAsync(imageData, language, options);
    }

    public async Task<OcrResult> ProcessAsync(byte[] imageData, OcrLanguage language = OcrLanguage.English, PreprocessingOptions? options = null)
    {
        Stopwatch sw = Stopwatch.StartNew();
        OcrResult result = new()
        {
            Language = language
        };

        try
        {
            options ??= PreprocessingOptions.Default;

            byte[] processedData;
            bool preprocessingApplied = RequiresPreprocessing(options);

            if (preprocessingApplied)
            {
                processedData = await _preprocessor.PreprocessAsync(imageData, options);
            }
            else
            {
                processedData = imageData;
            }

            result.PreprocessingApplied = preprocessingApplied;

            string tempImagePath = Path.Combine(Path.GetTempPath(), $"ocr_{Guid.NewGuid()}.png");

            try
            {
                await File.WriteAllBytesAsync(tempImagePath, processedData);

                string languageCode = language.ToTesseractCode();

                using TesseractEngine engine = new(_tessDataPath, languageCode, EngineMode.Default);
                using Pix img = Pix.LoadFromFile(tempImagePath);
                using Page page = engine.Process(img);

                result.Text = page.GetText();
                result.Confidence = page.GetMeanConfidence();
                result.Success = true;

                result.Metadata["CharacterCount"] = result.Text.Length;
                result.Metadata["WordCount"] = result.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                result.Metadata["LineCount"] = result.Text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
                result.Metadata["LanguageCode"] = languageCode;
                result.Metadata["ImageSizeKB"] = processedData.Length / 1024;
            }
            finally
            {
                if (File.Exists(tempImagePath))
                {
                    File.Delete(tempImagePath);
                }
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = ex.Message;
            throw new OcrException("Failed to process image", ex);
        }
        finally
        {
            sw.Stop();
            result.ProcessingTime = sw.Elapsed;
        }

        return result;
    }

    public async Task<byte[]> PreprocessImageAsync(string imagePath, PreprocessingOptions options)
    {
        if (!File.Exists(imagePath))
        {
            throw new FileNotFoundException("Image file not found", imagePath);
        }

        return await _preprocessor.PreprocessAsync(imagePath, options);
    }

    public async Task<byte[]> PreprocessImageAsync(Stream imageStream, PreprocessingOptions options)
    {
        return await _preprocessor.PreprocessAsync(imageStream, options);
    }

    public async Task<byte[]> PreprocessImageAsync(byte[] imageData, PreprocessingOptions options)
    {
        return await _preprocessor.PreprocessAsync(imageData, options);
    }

    private bool RequiresPreprocessing(PreprocessingOptions options)
    {
        return options.ApplyGrayscale ||
               options.ApplyBinarization ||
               options.ApplyNoiseReduction ||
               options.ApplyScaling ||
               options.ApplyContrast ||
               options.ApplySharpening;
    }

    private async Task<byte[]> ReadStreamAsync(Stream stream)
    {
        using MemoryStream ms = new();
        await stream.CopyToAsync(ms);
        return ms.ToArray();
    }
}