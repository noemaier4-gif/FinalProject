using Microsoft.ML.OnnxRuntime.Tensors;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace VisionLearn.Server.Services;

public static class ImagePreprocessor
{
    public const int InputSize = 224;
    private const int ResizeShortSide = 256;

    private static readonly float[] Mean = { 0.485f, 0.456f, 0.406f };
    private static readonly float[] Std = { 0.229f, 0.224f, 0.225f };

    public static DenseTensor<float> ToTensor(Stream imageStream)
    {
        using var image = Image.Load<Rgb24>(imageStream);

        image.Mutate(ctx => ctx.AutoOrient());

        float scale = (float)ResizeShortSide / Math.Min(image.Width, image.Height);
        int newWidth = Math.Max(InputSize, (int)Math.Round(image.Width * scale));
        int newHeight = Math.Max(InputSize, (int)Math.Round(image.Height * scale));
        image.Mutate(ctx => ctx.Resize(newWidth, newHeight));

        int left = (image.Width - InputSize) / 2;
        int top = (image.Height - InputSize) / 2;
        image.Mutate(ctx => ctx.Crop(new Rectangle(left, top, InputSize, InputSize)));

        var tensor = new DenseTensor<float>(new[] { 1, 3, InputSize, InputSize });

        const int planeSize = InputSize * InputSize;

        image.ProcessPixelRows(accessor =>
        {
            Span<float> data = tensor.Buffer.Span;

            for (int y = 0; y < accessor.Height; y++)
            {
                Span<Rgb24> row = accessor.GetRowSpan(y);
                for (int x = 0; x < row.Length; x++)
                {
                    int offset = y * InputSize + x;
                    data[offset] = (row[x].R / 255f - Mean[0]) / Std[0];
                    data[planeSize + offset] = (row[x].G / 255f - Mean[1]) / Std[1];
                    data[2 * planeSize + offset] = (row[x].B / 255f - Mean[2]) / Std[2];
                }
            }
        });

        return tensor;
    }
}
