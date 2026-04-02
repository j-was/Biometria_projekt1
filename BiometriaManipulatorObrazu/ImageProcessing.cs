using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using SixLabors.ImageSharp.Processing.Processors.Binarization;

namespace BiometriaManipulatorObrazu;

public static class ImageProcessing
{
    public static Image<Rgba32> ToStandardTVGrayscale(Image<Rgba32> src)
    {
        var dst = src.Clone();
        for (int y = 0; y < dst.Height; y++)
        {
            for (int x = 0; x < dst.Width; x++)
            {
                var p = dst[x, y];
                byte g = (byte)Math.Clamp((int)Math.Round(0.2126 * p.R + 0.7152 * p.G + 0.0722 * p.B), 0, 255);
                dst[x, y] = new Rgba32(g, g, g, p.A);
            }
        }

        return dst;
    }

    public static Image<Rgba32> ToYUVGrayscale(Image<Rgba32> src)
    {
        var dst = src.Clone();
        for (int y = 0; y < dst.Height; y++)
        {
            for (int x = 0; x < dst.Width; x++)
            {
                var p = dst[x, y];
                byte g = (byte)Math.Clamp((int)Math.Round(0.299 * p.R + 0.587 * p.G + 0.114 * p.B), 0, 255);
                dst[x, y] = new Rgba32(g, g, g, p.A);
            }
        }

        return dst;
    }

    public static Image<Rgba32> ToMeanGrayscale(Image<Rgba32> src)
    {
        var dst = src.Clone();
        for (int y = 0; y < dst.Height; y++)
        {
            for (int x = 0; x < dst.Width; x++)
            {
                var p = dst[x, y];
                byte g = (byte)Math.Clamp((p.R + p.G + p.B) / 3, 0, 255);
                dst[x, y] = new Rgba32(g, g, g, p.A);
            }
        }

        return dst;
    }

    public static Image<Rgba32> ToMidRangeGrayscale(Image<Rgba32> src)
    {
        var dst = src.Clone();
        for (int y = 0; y < dst.Height; y++)
        {
            for (int x = 0; x < dst.Width; x++)
            {
                var p = dst[x, y];
                byte g = (byte)Math.Clamp(
                    (int)(Math.Max(p.R, Math.Max(p.G, p.B) + Math.Min(p.R, Math.Min(p.G, p.B))) / 2), 0, 255);
                dst[x, y] = new Rgba32(g, g, g, p.A);
            }
        }

        return dst;
    }

    public static Image<Rgba32> ToEyeSensGrayscale(Image<Rgba32> src)
    {
        var dst = src.Clone();
        for (int y = 0; y < dst.Height; y++)
        {
            for (int x = 0; x < dst.Width; x++)
            {
                var p = dst[x, y];
                byte g = (byte)Math.Clamp((int)Math.Round(0.333 * p.R + 0.556 * p.G + 0.111 * p.B), 0, 255);
                dst[x, y] = new Rgba32(g, g, g, p.A);
            }
        }

        return dst;
    }


    public static Image<Rgba32> Negative(Image<Rgba32> src)
    {
        var dst = src.Clone();
        for (int y = 0; y < dst.Height; y++)
        {
            for (int x = 0; x < dst.Width; x++)
            {
                var p = dst[x, y];
                dst[x, y] = new Rgba32((byte)(255 - p.R), (byte)(255 - p.G), (byte)(255 - p.B), p.A);
            }
        }

        return dst;
    }

    public static Image<Rgba32> AdjustBrightness(Image<Rgba32> src, int offset)
    {
        var dst = src.Clone();
        for (int y = 0; y < dst.Height; y++)
        {
            for (int x = 0; x < dst.Width; x++)
            {
                var p = dst[x, y];
                dst[x, y] = new Rgba32(
                    (byte)Math.Clamp(p.R + offset, 0, 255),
                    (byte)Math.Clamp(p.G + offset, 0, 255),
                    (byte)Math.Clamp(p.B + offset, 0, 255),
                    p.A);
            }
        }

        return dst;
    }

    public static Image<Rgba32> AdjustContrast(Image<Rgba32> src, double factor)
    {
        var dst = src.Clone();
        for (int y = 0; y < dst.Height; y++)
        {
            for (int x = 0; x < dst.Width; x++)
            {
                var p = dst[x, y];
                byte r = ToContrastChannel(p.R, factor);
                byte g = ToContrastChannel(p.G, factor);
                byte b = ToContrastChannel(p.B, factor);
                dst[x, y] = new Rgba32(r, g, b, p.A);
            }
        }

        return dst;
    }

    private static byte ToContrastChannel(byte value, double factor)
    {
        var adjusted = 128 + factor * (value - 128);
        return (byte)Math.Clamp(adjusted, 0, 255);
    }

    public static Image<Rgba32> Binarize(Image<Rgba32> src, int threshold)
    {
        var gray = ToStandardTVGrayscale(src);
        var dst = gray.Clone();
        threshold = Math.Clamp(threshold, 0, 255);

        for (int y = 0; y < dst.Height; y++)
        {
            for (int x = 0; x < dst.Width; x++)
            {
                byte v = dst[x, y].R >= threshold ? (byte)255 : (byte)0;
                dst[x, y] = new Rgba32(v, v, v, 255);
            }
        }

        return dst;
    }
    
    // public static Image<Rgba32> BinarizeNiblack(Image<Rgba32> src)
    // {
    //     int windowSize = 15;
    //     double k = -0.2;
    //     double bias = 0;
    //     var gray = ToStandardTVGrayscale(src);
    //     var dst = src.Clone();
    //
    //     int radius = windowSize / 2;
    //
    //     double[,] thresholds = new double[gray.Width, gray.Height];
    //
    //     for (int y = 0; y < gray.Height; y++)
    //     {
    //         for (int x = 0; x < gray.Width; x++)
    //         {
    //             double sum = 0;
    //             double sumSq = 0;
    //             int pixelCount = 0;
    //
    //             for (int ky = -radius; ky <= radius; ky++)
    //             {
    //                 int sy = y + ky;
    //                 if (sy < 0 || sy >= gray.Height) continue;
    //
    //                 for (int kx = -radius; kx <= radius; kx++)
    //                 {
    //                     int sx = x + kx;
    //                     if (sx < 0 || sx >= gray.Width) continue;
    //
    //                     byte intensity = gray[sx, sy].R;
    //                     sum += intensity;
    //                     sumSq += intensity * intensity;
    //                     pixelCount++;
    //                 }
    //             }
    //
    //             double mean = sum / pixelCount;
    //             double variance = (sumSq / pixelCount) - (mean * mean);
    //             double stdDev = Math.Sqrt(Math.Max(variance, 0));
    //
    //             double threshold = mean + k * stdDev + bias;
    //             thresholds[x, y] = threshold;
    //         }
    //     }
    //
    //     for (int y = 0; y < gray.Height; y++)
    //     {
    //         for (int x = 0; x < gray.Width; x++)
    //         {
    //             byte binaryValue = gray[x, y].R > thresholds[x, y] ? (byte)255 : (byte)0;
    //             dst[x, y] = new Rgba32(binaryValue, binaryValue, binaryValue, dst[x, y].A);
    //         }
    //     }
    //
    //     return dst;
    // }

    // public static Image<Rgba32> BinarizeBernsen(Image<Rgba32> src)
    // {
    //     int windowSize = 15;
    //     double contrastFactor = 0.15;
    //     var gray = ToStandardTVGrayscale(src);
    //     var dst = src.Clone();
    //
    //     int radius = windowSize / 2;
    //
    //     byte[,] localMin = new byte[gray.Width, gray.Height];
    //     byte[,] localMax = new byte[gray.Width, gray.Height];
    //
    //     for (int y = 0; y < gray.Height; y++)
    //     {
    //         for (int x = 0; x < gray.Width; x++)
    //         {
    //             byte min = 255;
    //             byte max = 0;
    //
    //             for (int ky = -radius; ky <= radius; ky++)
    //             {
    //                 int sy = y + ky;
    //                 if (sy < 0 || sy >= gray.Height) continue;
    //
    //                 for (int kx = -radius; kx <= radius; kx++)
    //                 {
    //                     int sx = x + kx;
    //                     if (sx < 0 || sx >= gray.Width) continue;
    //
    //                     byte val = gray[sx, sy].R;
    //                     if (val < min) min = val;
    //                     if (val > max) max = val;
    //                 }
    //             }
    //
    //             localMin[x, y] = min;
    //             localMax[x, y] = max;
    //         }
    //     }
    //
    //     double globalMean = 0;
    //     for (int y = 0; y < gray.Height; y++)
    //     for (int x = 0; x < gray.Width; x++)
    //         globalMean += gray[x, y].R;
    //     globalMean /= (gray.Width * gray.Height);
    //
    //     for (int y = 0; y < gray.Height; y++)
    //     {
    //         for (int x = 0; x < gray.Width; x++)
    //         {
    //             int contrast = localMax[x, y] - localMin[x, y];
    //             int threshold = (localMin[x, y] + localMax[x, y]) / 2;
    //
    //             int dynamicContrastThreshold = (int)(contrastFactor * 255);
    //
    //             byte binaryValue;
    //             if (contrast < dynamicContrastThreshold)
    //             {
    //                 binaryValue = gray[x, y].R > globalMean ? (byte)255 : (byte)0;
    //             }
    //             else
    //             {
    //                 binaryValue = gray[x, y].R > threshold ? (byte)255 : (byte)0;
    //             }
    //
    //             dst[x, y] = new Rgba32(binaryValue, binaryValue, binaryValue, dst[x, y].A);
    //         }
    //     }
    //
    //     return dst;
    // }

    public static int OtsuThreshold(Image<Rgba32> src)
    {
        var gray = ToStandardTVGrayscale(src);

        int[] hist = new int[256];
        int totalPixels = gray.Width * gray.Height;

        for (int y = 0; y < gray.Height; y++)
        {
            for (int x = 0; x < gray.Width; x++)
            {
                hist[gray[x, y].R]++;
            }
        }

        double sum = 0;
        for (int i = 0; i < 256; i++)
        {
            sum += i * hist[i];
        }

        double sumB = 0;
        int wB = 0;
        int wF = 0;

        double maxVariance = 0;
        int threshold = 0;

        for (int t = 0; t < 256; t++)
        {
            wB += hist[t];
            if (wB == 0) continue;

            wF = totalPixels - wB;
            if (wF == 0) break;

            sumB += t * hist[t];

            double meanB = sumB / wB;
            double meanF = (sum - sumB) / wF;

            double variance = wB * wF * (meanB - meanF) * (meanB - meanF);

            if (variance > maxVariance)
            {
                maxVariance = variance;
                threshold = t;
            }
        }

        return threshold;
    }

    public static Image<Rgba32> Convolution(Image<Rgba32> src, int[,] kernel)
    {
        int size = kernel.GetLength(0);
        if (size != kernel.GetLength(1))
            throw new ArgumentException("Kernel must be square.", nameof(kernel));
        if (size % 2 == 0)
            throw new ArgumentException("Kernel size must be odd.", nameof(kernel));

        int radius = size / 2;
        var dst = src.Clone();
        int sum = 0;

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                sum += kernel[i, j];
            }
        }

        sum = sum != 0 ? sum : 1;

        for (int y = 0; y < src.Height; y++)
        {
            for (int x = 0; x < src.Width; x++)
            {
                double r = 0, g = 0, b = 0;

                for (int ky = -radius; ky <= radius; ky++)
                {
                    int sy = Clamp(y + ky, 0, src.Height - 1);

                    for (int kx = -radius; kx <= radius; kx++)
                    {
                        int sx = Clamp(x + kx, 0, src.Width - 1);
                        int w = kernel[ky + radius, kx + radius];
                        var p = src[sx, sy];
                        r += p.R * w;
                        g += p.G * w;
                        b += p.B * w;
                    }
                }

                r /= sum;
                g /= sum;
                b /= sum;
                dst[x, y] = new Rgba32(
                    (byte)Math.Clamp((int)Math.Round(r), 0, 255),
                    (byte)Math.Clamp((int)Math.Round(g), 0, 255),
                    (byte)Math.Clamp((int)Math.Round(b), 0, 255),
                    255);
            }
        }

        return dst;
    }

    public static int[,] GetMeanKernel(int size)
    {
        if (size < 1 || size % 2 == 0)
            throw new ArgumentException("Kernel size must be odd and positive.", nameof(size));

        var kernel = new int[size, size];
        int value = 1;

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
            kernel[y, x] = value;

        return kernel;
    }

    public static int[,] GetGaussian3x3() => new int[,]
    {
        { 1, 3, 1 },
        { 3, 16, 3 },
        { 1, 3, 1 }
    };

    public static int[,] GetSharpenKernel() => new int[,]
    {
        { 0, -1, 0 },
        { -1, 5, -1 },
        { 0, -1, 0 }
    };

    public static Image<Rgba32> RobertsEdge(Image<Rgba32> src)
    {
        var gray = ToStandardTVGrayscale(src);
        var dst = gray.Clone();

        for (int y = 0; y < gray.Height - 1; y++)
        {
            for (int x = 0; x < gray.Width - 1; x++)
            {
                int p00 = gray[x, y].R;
                int p01 = gray[x + 1, y].R;
                int p10 = gray[x, y + 1].R;
                int p11 = gray[x + 1, y + 1].R;

                
                int g1 = Math.Abs(p00 - p11);
                int g2 = Math.Abs(p01 - p10);


                int mag = Math.Clamp(g1+g2, 0, 255);
                dst[x, y] = new Rgba32((byte)mag, (byte)mag, (byte)mag, 255);
            }
        }

        return dst;
    }

    public static Image<Rgba32> AltRobertsEdge(Image<Rgba32> src)
    {
        var gray = ToStandardTVGrayscale(src);
        var dst = gray.Clone();

        for (int y = 0; y < gray.Height - 1; y++)
        {
            for (int x = 0; x < gray.Width - 1; x++)
            {
                int p00 = gray[x, y].R;
                int p01 = gray[x + 1, y].R;
                int p10 = gray[x, y + 1].R;
                int p11 = gray[x + 1, y + 1].R;

                int g1 = Math.Abs(p00 - p01);
                int g2 = Math.Abs(p00 - p10);


                int mag = Math.Clamp(g1+g2, 0, 255);
                dst[x, y] = new Rgba32((byte)mag, (byte)mag, (byte)mag, 255);
            }
        }

        return dst;
    }

    public static int[,] GetSobelKernel(int id = 0)
    {
        switch (id)
        {
            case 0:
                return new int[,]
                {
                    { -1, 0, 1 },
                    { -2, 0, 2 },
                    { -1, 0, 1 }
                };
            case 1:
                return new int[,]
                {
                    { 0, 1, 2 },
                    { -1, 0, 1 },
                    { -2, -1, 0 }
                };
            case 2:
                return new int[,]
                {
                    { 1, 2, 1 },
                    { 0, 0, 0 },
                    { -1, -2, -1 }
                };
            case 3:
                return new int[,]
                {
                    { 2, 1, 0 },
                    { 1, 0, -1 },
                    { 0, -1, -2 }
                };
            case 4:
                return new int[,]
                {
                    { 1, 0, -1 },
                    { 2, 0, -2 },
                    { 1, 0, -1 }
                };
            case 5:
                return new int[,]
                {
                    { 0, -1, -2 },
                    { 1, 0, -1 },
                    { 2, 1, 0 }
                };
            case 6:
                return new int[,]
                {
                    { -1, -2, -1 },
                    { 0, 0, 0 },
                    { 1, 2, 1 }
                };
            case 7:
                return new int[,]
                {
                    { -2, -1, 0 },
                    { -1, 0, 1 },
                    { 0, 1, 2 }
                };
        }

        return new int[,]
        {
            { -1, 0, 1 },
            { -2, 0, 2 },
            { -1, 0, 1 }
        };
    }

    public static Image<Rgba32> SobelEdges(Image<Rgba32> src)
    {
        var gray = ToStandardTVGrayscale(src);
        var dst = gray.Clone();

        int[,] gx =
        {
            { -1, 0, 1 },
            { -2, 0, 2 },
            { -1, 0, 1 }
        };

        int[,] gy =
        {
            { -1, -2, -1 },
            { 0, 0, 0 },
            { 1, 2, 1 }
        };

        for (int y = 1; y < gray.Height - 1; y++)
        {
            for (int x = 1; x < gray.Width - 1; x++)
            {
                int sx = 0;
                int sy = 0;

                for (int ky = -1; ky <= 1; ky++)
                {
                    for (int kx = -1; kx <= 1; kx++)
                    {
                        int v = gray[x + kx, y + ky].R;
                        sx += v * gx[ky + 1, kx + 1];
                        sy += v * gy[ky + 1, kx + 1];
                    }
                }

                int mag = Math.Clamp((int)Math.Round(Math.Sqrt(sx * sx + sy * sy)), 0, 255);
                dst[x, y] = new Rgba32((byte)mag, (byte)mag, (byte)mag, 255);
            }
        }

        return dst;
    }

    public static Image<Rgba32> PrewittEdge(Image<Rgba32> src)
    {
        var gray = ToStandardTVGrayscale(src);
        var dst = gray.Clone();

        int[,] gx =
        {
            { -1, 0, 1 },
            { -1, 0, 1 },
            { -1, 0, 1 }
        };

        int[,] gy =
        {
            { -1, -1, -1 },
            { 0, 0, 0 },
            { 1, 1, 1 }
        };

        for (int y = 1; y < gray.Height - 1; y++)
        {
            for (int x = 1; x < gray.Width - 1; x++)
            {
                int sx = 0;
                int sy = 0;

                for (int ky = -1; ky <= 1; ky++)
                {
                    for (int kx = -1; kx <= 1; kx++)
                    {
                        int v = gray[x + kx, y + ky].R;
                        sx += v * gx[ky + 1, kx + 1];
                        sy += v * gy[ky + 1, kx + 1];
                    }
                }

                int mag = Math.Clamp((int)Math.Round(Math.Sqrt(sx * sx + sy * sy)), 0, 255);
                dst[x, y] = new Rgba32((byte)mag, (byte)mag, (byte)mag, 255);
            }
        }

        return dst;
    }

    public static Image<Rgba32> LaplaceEdge(Image<Rgba32> src)
    {
        var gray = ToStandardTVGrayscale(src);
        var dst = gray.Clone();

        int[,] kernel = new int[,]
        {
            { -1, -1, -1 },
            { -1, 8, -1 },
            { -1, -1, -1 }
        };


        for (int y = 1; y < gray.Height - 1; y++)
        {
            for (int x = 1; x < gray.Width - 1; x++)
            {
                int sum = 0;

                for (int ky = -1; ky <= 1; ky++)
                {
                    for (int kx = -1; kx <= 1; kx++)
                    {
                        int v = gray[x + kx, y + ky].R;
                        sum += v * kernel[ky + 1, kx + 1];
                    }
                }
                int mag = Math.Clamp(Math.Abs(sum), 0, 255);
                dst[x, y] = new Rgba32((byte)mag, (byte)mag, (byte)mag, 255);
            }
        }

        return dst;
    }


    public static (int[] R, int[] G, int[] B, int[] Gray) Histogram(Image<Rgba32> src)
    {
        var gray = ToStandardTVGrayscale(src);

        var histR = new int[256];
        var histG = new int[256];
        var histB = new int[256];
        var histGray = new int[256];

        for (int y = 0; y < src.Height; y++)
        for (int x = 0; x < src.Width; x++)
        {
            histR[src[x, y].R]++;
            histG[src[x, y].G]++;
            histB[src[x, y].B]++;
            histGray[gray[x, y].R]++;
        }

        return (histR, histG, histB, histGray);
    }

    public static (int[] horizontal, int[] vertical) Projections(Image<Rgba32> src)
    {
        var binary = Binarize(src, 128);
        int[] horizontal = new int[binary.Height];
        int[] vertical = new int[binary.Width];

        for (int y = 0; y < binary.Height; y++)
        {
            for (int x = 0; x < binary.Width; x++)
            {
                if (binary[x, y].R > 0)
                {
                    horizontal[y]++;
                    vertical[x]++;
                }
            }
        }

        return (horizontal, vertical);
    }

    public static bool TryParseKernel(string text, out int[,] kernel, out string error)
    {
        kernel = default!;
        error = string.Empty;

        var lines = text
            .Split((char[])['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line =>
                Regex.Split(line.Trim(), @"[\s,;]+").Where(s => !string.IsNullOrWhiteSpace(s)).ToArray())
            .Where(parts => parts.Length > 0)
            .ToArray();

        if (lines.Length == 0)
        {
            error = "Kernel is empty.";
            return false;
        }

        int size = lines[0].Length;
        if (size % 2 == 0)
        {
            error = "Kernel size must be odd.";
            return false;
        }

        if (lines.Any(line => line.Length != size))
        {
            error = "All rows must have the same number of values.";
            return false;
        }

        if (lines.Length != size)
        {
            error = "Kernel must be square.";
            return false;
        }

        var parsed = new int[size, size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                if (!int.TryParse(lines[y][x], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                {
                    error = $"Cannot parse value '{lines[y][x]}' at row {y + 1}, column {x + 1}.";
                    return false;
                }

                parsed[y, x] = value;
            }
        }

        kernel = parsed;
        return true;
    }

    private static int Clamp(int value, int min, int max) => value < min ? min : value > max ? max : value;
}