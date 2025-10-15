namespace CdCSharp.OCR.Models;
public class PreprocessingOptions
{
    public bool ApplyGrayscale { get; set; } = true;
    public bool ApplyBinarization { get; set; } = true;
    public int BinarizationThreshold { get; set; } = 128;
    public bool ApplyNoiseReduction { get; set; } = true;
    public float NoiseReductionSigma { get; set; } = 0.5f;
    public bool ApplyScaling { get; set; } = true;
    public int TargetWidth { get; set; } = 2000;
    public bool ApplyContrast { get; set; } = true;
    public float ContrastFactor { get; set; } = 1.5f;
    public bool ApplySharpening { get; set; } = true;

    public static PreprocessingOptions Default => new();

    public static PreprocessingOptions None => new()
    {
        ApplyGrayscale = false,
        ApplyBinarization = false,
        ApplyNoiseReduction = false,
        ApplyScaling = false,
        ApplyContrast = false,
        ApplySharpening = false
    };

    public static PreprocessingOptions Aggressive => new()
    {
        ApplyGrayscale = true,
        ApplyBinarization = true,
        BinarizationThreshold = 140,
        ApplyNoiseReduction = true,
        NoiseReductionSigma = 1.0f,
        ApplyScaling = true,
        TargetWidth = 2500,
        ApplyContrast = true,
        ContrastFactor = 2.0f,
        ApplySharpening = true
    };
}