using Avalonia.Controls;
using AvaImage = Avalonia.Controls.Image;
using Avalonia.Media.Imaging;
using Avalonia.Markup.Xaml;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.IO;

namespace BiometriaManipulatorObrazu;

public partial class ProjectionWindow : Window
{
    private AvaImage HorizontalImageGetter => this.FindControl<AvaImage>("HorizontalImage");
    private AvaImage VerticalImageGetter => this.FindControl<AvaImage>("VerticalImage");

    public ProjectionWindow(int[] horizontal, int[] vertical)
    {
        InitializeComponent();
        HorizontalImageGetter.Source = ToProjectionBitmap(horizontal);
        VerticalImageGetter.Source = ToProjectionBitmap(vertical);
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private static Bitmap ToProjectionBitmap(int[] data)
    {
        const int width = 1000;
        const int height = 240;
        using var img = new Image<Rgba32>(width, height, new Rgba32(255, 255, 255));

        int max = data.Max();
        if (max == 0) max = 1;

        DrawAxes(img);

        int plotLeft = 40;
        int plotTop = 20;
        int plotBottom = height - 40;
        int plotHeight = plotBottom - plotTop;
        int plotWidth = width - plotLeft - 20;

        for (int i = 0; i < data.Length; i++)
        {
            int barX0 = plotLeft + (i * plotWidth) / data.Length;
            int barX1 = plotLeft + ((i + 1) * plotWidth) / data.Length;
            int barHeight = (data[i] * plotHeight) / max;
            int y0 = plotBottom - barHeight;
            FillRect(img, barX0, y0, Math.Max(1, barX1 - barX0), barHeight, new Rgba32(60, 60, 60));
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
        for (int x = 30; x < width - 10; x++)
            img[x, height - 40] = new Rgba32(0, 0, 0);
        for (int y = 20; y < height - 30; y++)
            img[40, y] = new Rgba32(0, 0, 0);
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
