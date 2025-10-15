using CdCSharp.OCR.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace CdCSharp.OCR;
public class ImagePreprocessor
{
    public async Task<byte[]> PreprocessAsync(Stream imageStream, PreprocessingOptions options)
    {
        using Image<Rgba32> image = await Image.LoadAsync<Rgba32>(imageStream);
        return Preprocess(image, options);
    }

    public async Task<byte[]> PreprocessAsync(string imagePath, PreprocessingOptions options)
    {
        using Image<Rgba32> image = await Image.LoadAsync<Rgba32>(imagePath);
        return Preprocess(image, options);
    }

    public async Task<byte[]> PreprocessAsync(byte[] imageData, PreprocessingOptions options)
    {
        using MemoryStream ms = new(imageData);
        using Image<Rgba32> image = await Image.LoadAsync<Rgba32>(ms);
        return Preprocess(image, options);
    }

    private byte[] Preprocess(Image<Rgba32> image, PreprocessingOptions options)
    {
        if (options.ApplyScaling && image.Width < options.TargetWidth)
        {
            float scaleFactor = (float)options.TargetWidth / image.Width;
            int newHeight = (int)(image.Height * scaleFactor);
            image.Mutate(x => x.Resize(options.TargetWidth, newHeight));
        }

        if (options.ApplyGrayscale)
        {
            image.Mutate(x => x.Grayscale());
        }

        if (options.ApplyContrast)
        {
            image.Mutate(x => x.Contrast(options.ContrastFactor));
        }

        if (options.ApplySharpening)
        {
            image.Mutate(x => x.GaussianSharpen());
        }

        if (options.ApplyNoiseReduction)
        {
            image.Mutate(x => x.GaussianBlur(options.NoiseReductionSigma));
        }

        if (options.ApplyBinarization)
        {
            ApplyBinarization(image, options.BinarizationThreshold);
        }

        using MemoryStream ms = new();
        image.SaveAsPng(ms);
        return ms.ToArray();
    }

    private void ApplyBinarization(Image<Rgba32> image, int threshold)
    {
        image.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height; y++)
            {
                Span<Rgba32> pixelRow = accessor.GetRowSpan(y);

                for (int x = 0; x < pixelRow.Length; x++)
                {
                    ref Rgba32 pixel = ref pixelRow[x];

                    int gray = (int)((0.299 * pixel.R) + (0.587 * pixel.G) + (0.114 * pixel.B));

                    byte binaryValue = gray >= threshold ? (byte)255 : (byte)0;

                    pixel.R = binaryValue;
                    pixel.G = binaryValue;
                    pixel.B = binaryValue;
                }
            }
        });
    }
}