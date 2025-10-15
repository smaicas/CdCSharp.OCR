using CdCSharp.OCR.Models;

namespace CdCSharp.OCR.Interfaces;
public interface IOcrService
{
    Task<OcrResult> ProcessAsync(string imagePath, OcrLanguage language = OcrLanguage.English, PreprocessingOptions? options = null);
    Task<OcrResult> ProcessAsync(Stream imageStream, OcrLanguage language = OcrLanguage.English, PreprocessingOptions? options = null);
    Task<OcrResult> ProcessAsync(byte[] imageData, OcrLanguage language = OcrLanguage.English, PreprocessingOptions? options = null);

    Task<byte[]> PreprocessImageAsync(string imagePath, PreprocessingOptions options);
    Task<byte[]> PreprocessImageAsync(Stream imageStream, PreprocessingOptions options);
    Task<byte[]> PreprocessImageAsync(byte[] imageData, PreprocessingOptions options);
}