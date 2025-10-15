namespace CdCSharp.OCR.Models;
public class OcrResult
{
    public bool Success { get; set; }
    public string Text { get; set; } = string.Empty;
    public float Confidence { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public TimeSpan ProcessingTime { get; set; }
    public OcrLanguage Language { get; set; }
    public bool PreprocessingApplied { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}
