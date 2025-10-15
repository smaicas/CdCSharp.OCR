namespace CdCSharp.OCR.Models;
public enum OcrLanguage
{
    English,
    Spanish,
    EnglishAndSpanish
}

public static class OcrLanguageExtensions
{
    public static string ToTesseractCode(this OcrLanguage language)
    {
        return language switch
        {
            OcrLanguage.English => "eng",
            OcrLanguage.Spanish => "spa",
            OcrLanguage.EnglishAndSpanish => "eng+spa",
            _ => "eng"
        };
    }
}