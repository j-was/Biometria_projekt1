using Avalonia.Controls;
using AvaImage = Avalonia.Controls.Image;
using Avalonia.Media.Imaging;
using Avalonia.Markup.Xaml;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.IO;

namespace BiometriaManipulatorObrazu;

public partial class HistogramWindow : Window
{
    private AvaImage RHistogramImageGetter => this.FindControl<AvaImage>("HistogramRImage");
    private AvaImage GHistogramImageGetter => this.FindControl<AvaImage>("HistogramGImage");
    private AvaImage BHistogramImageGetter => this.FindControl<AvaImage>("HistogramBImage");
    private AvaImage GrayHistogramImageGetter => this.FindControl<AvaImage>("HistogramGreyImage");

    public HistogramWindow((int[] R, int[] G, int[] B, int[] Gray) histograms)
    {
        InitializeComponent();
        RHistogramImageGetter.Source = ToHistogramBitmap(histograms.R, new Rgba32(255,80,80));
        GHistogramImageGetter.Source = ToHistogramBitmap(histograms.G, new Rgba32(80, 255, 80));
        BHistogramImageGetter.Source = ToHistogramBitmap(histograms.B, new Rgba32(80, 80, 255));
        GrayHistogramImageGetter.Source = ToHistogramBitmap(histograms.Gray, new Rgba32(80, 80, 80));
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private static Bitmap ToHistogramBitmap(int[] hist, Rgba32 color)
    {
        const int width = 400;
        const int height = 300;
        using var img = new Image<Rgba32>(width, height, new Rgba32(255, 255, 255));

        DrawAxes(img);

        int max = hist.Max();
        if (max == 0) max = 1;

        int plotLeft = 30;
        int plotTop = 20;
        int plotBottom = height - 30;
        int plotHeight = plotBottom - plotTop;
        int plotWidth = width - plotLeft - 20;

        for (int i = 0; i < 256; i++)
        {
            int barX0 = plotLeft + (i * plotWidth) / 256;
            int barX1 = plotLeft + ((i + 1) * plotWidth) / 256;
            int barHeight = (hist[i] * plotHeight) / max;
            int y0 = plotBottom - barHeight;
            FillRect(img, barX0, y0, Math.Max(1, barX1 - barX0), barHeight, color);
        }

        var ms = new MemoryStream();
        img.SaveAsPng(ms);
        ms.Position = 0;
        return new Bitmap(ms);
    }

    private static void DrawAxes(Image<Rgba32> img)
    {
        int width = img.Width;
        int height = img.Height;
        for (int x = 30; x < width - 20; x++)
            img[x, height - 30] = new Rgba32(0, 0, 0);
        for (int y = 20; y < height - 30; y++)
            img[30, y] = new Rgba32(0, 0, 0);
    }

    private static void FillRect(Image<Rgba32> img, int x, int y, int w, int h, Rgba32 color)
    {
        int x2 = Math.Min(img.Width, x + w);
        int y2 = Math.Min(img.Height, y + h);
        for (int yy = Math.Max(0, y); yy < y2; yy++)
        {
            for (int xx = Math.Max(0, x); xx < x2; xx++)
            {
                img[xx, yy] = color;
            }
        }
    }
}
