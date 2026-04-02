using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using AvaImage = Avalonia.Controls.Image;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls.PanAndZoom;

namespace BiometriaManipulatorObrazu;

public partial class MainWindow : Window
{
    private Image<Rgba32>? _originalImage;
    private Image<Rgba32>? _previewImage;
    private string? _loadedFilePath;


    public MainWindow()
    {
        InitializeComponent();
        _originalImageControl = this.FindControl<AvaImage>("OriginalImageControl") ??
                                throw new InvalidOperationException("OriginalImageControl not found.");
        _previewImageControl = this.FindControl<AvaImage>("PreviewImageControl") ??
                               throw new InvalidOperationException("PreviewImageControl not found.");
        _originalZoomControl = this.FindControl<ZoomBorder>("OriginalZoomBorder") ??
                               throw new InvalidOperationException("OriginalZoomBorder not found.");
        _previewZoomControl = this.FindControl<ZoomBorder>("PreviewZoomBorder") ??
                              throw new InvalidOperationException("PreviewZoomBorder not found.");
    }

    private void InitializeComponent()
    {
        Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
    }

    private readonly AvaImage _originalImageControl;
    private readonly AvaImage _previewImageControl;
    private readonly ZoomBorder _originalZoomControl;
    private readonly ZoomBorder _previewZoomControl;

    private async void OnOpenClicked(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = false,
            Title = "Open image",
            FileTypeFilter =
            [
                new FilePickerFileType("Images")
                {
                    Patterns = ["*.png", "*.jpg", "*.jpeg", "*.bmp", "*.gif"]
                }
            ]
        });

        if (files.Count == 0)
            return;

        await LoadImageFromFileAsync(files[0]);
    }

    private async Task LoadImageFromFileAsync(IStorageFile file)
    {
        await using var stream = await file.OpenReadAsync();
        var loaded = await SixLabors.ImageSharp.Image.LoadAsync<Rgba32>(stream);

        _originalImage?.Dispose();
        _previewImage?.Dispose();

        _originalImage = loaded;
        _previewImage = loaded.Clone();
        _loadedFilePath = file.Name;
        RefreshImageControls();
    }

    private async void OnSavePreviewClicked(object? sender, RoutedEventArgs e)
    {
        if (_previewImage is null)
            return;

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save preview as",
            DefaultExtension = "png",
            SuggestedFileName = string.IsNullOrWhiteSpace(_loadedFilePath)
                ? "image"
                : Path.GetFileNameWithoutExtension(_loadedFilePath),
            FileTypeChoices =
            [
                new FilePickerFileType("PNG") { Patterns = ["*.png"] },
                new FilePickerFileType("JPEG") { Patterns = ["*.jpg", "*.jpeg"] },
                new FilePickerFileType("BMP") { Patterns = ["*.bmp"] }
            ]
        });

        if (file is null)
            return;

        await using var stream = await file.OpenWriteAsync();
        await SaveImageAsync(_previewImage, file.Name, stream);
    }

    private async Task SaveImageAsync(Image<Rgba32> image, string fileName, Stream stream)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (ext is ".jpg" or ".jpeg")
            await image.SaveAsJpegAsync(stream);
        else if (ext is ".bmp")
            await image.SaveAsBmpAsync(stream);
        else
            await image.SaveAsPngAsync(stream);
    }
    

private void OnExitClicked(object? sender, RoutedEventArgs e) => Close();

    private void OnStandardGreyscaleClicked(object? sender, RoutedEventArgs e)
        => ApplyToOriginal(ImageProcessing.ToStandardTVGrayscale);

    private void OnYUVGreyscaleClicked(object? sender, RoutedEventArgs e)
        => ApplyToOriginal(ImageProcessing.ToYUVGrayscale);

    private void OnMeanGreyscaleClicked(object? sender, RoutedEventArgs e)
        => ApplyToOriginal(ImageProcessing.ToMeanGrayscale);

    private void OnMidRangeGreyscaleClicked(object? sender, RoutedEventArgs e)
        => ApplyToOriginal(ImageProcessing.ToMidRangeGrayscale);

    private void OnEyeSensGreyscaleClicked(object? sender, RoutedEventArgs e)
        => ApplyToOriginal(ImageProcessing.ToEyeSensGrayscale);

    private void OnNegativeClicked(object? sender, RoutedEventArgs e) => ApplyToOriginal(ImageProcessing.Negative);

    private void OnMeanClicked(object? sender, RoutedEventArgs e) =>
        ApplyToOriginal(img => ImageProcessing.Convolution(img, ImageProcessing.GetMeanKernel(3)));
    private void OnGaussianClicked(object? sender, RoutedEventArgs e) =>
        ApplyToOriginal(img => ImageProcessing.Convolution(img, ImageProcessing.GetGaussian3x3()));

    private void OnSharpenClicked(object? sender, RoutedEventArgs e) => ApplyToOriginal(img =>
        ImageProcessing.Convolution(img, ImageProcessing.GetSharpenKernel()));

    private void OnRobertsClicked(object? sender, RoutedEventArgs e) => ApplyToOriginal(ImageProcessing.RobertsEdge);
    private void OnAltRobertsClicked(object? sender, RoutedEventArgs e) => ApplyToOriginal(ImageProcessing.AltRobertsEdge);
    private void OnSobelClicked(object? sender, RoutedEventArgs e) => ApplyToOriginal(ImageProcessing.SobelEdges);
    private void On0SobelClicked(object? sender, RoutedEventArgs e) => 
        ApplyToOriginal(img => ImageProcessing.Convolution(img, ImageProcessing.GetSobelKernel(0)));
    private void On45SobelClicked(object? sender, RoutedEventArgs e) => 
        ApplyToOriginal(img => ImageProcessing.Convolution(img, ImageProcessing.GetSobelKernel(1)));
    private void On90SobelClicked(object? sender, RoutedEventArgs e) => 
        ApplyToOriginal(img => ImageProcessing.Convolution(img, ImageProcessing.GetSobelKernel(2)));
    private void On135SobelClicked(object? sender, RoutedEventArgs e) => 
        ApplyToOriginal(img => ImageProcessing.Convolution(img, ImageProcessing.GetSobelKernel(3)));
    private void On180SobelClicked(object? sender, RoutedEventArgs e) => 
        ApplyToOriginal(img => ImageProcessing.Convolution(img, ImageProcessing.GetSobelKernel(4)));
    
    private void On225SobelClicked(object? sender, RoutedEventArgs e) => 
        ApplyToOriginal(img => ImageProcessing.Convolution(img, ImageProcessing.GetSobelKernel(5)));
    
    private void On270SobelClicked(object? sender, RoutedEventArgs e) => 
        ApplyToOriginal(img => ImageProcessing.Convolution(img, ImageProcessing.GetSobelKernel(6)));
    
    private void On315SobelClicked(object? sender, RoutedEventArgs e) => 
        ApplyToOriginal(img => ImageProcessing.Convolution(img, ImageProcessing.GetSobelKernel(7)));
    private void OnPrewittClicked(object? sender, RoutedEventArgs e) => ApplyToOriginal(ImageProcessing.PrewittEdge);
    private void OnLaplaceClicked(object? sender, RoutedEventArgs e) => ApplyToOriginal(ImageProcessing.LaplaceEdge);

    private void PreviewImageDoubleTapped(object? sender, RoutedEventArgs e) => ResetZoomPreview();
    private void OriginalImageDoubleTapped(object? sender, RoutedEventArgs e) => ResetZoomOriginal();

    // private void OnBinarizeBernsenClicked(object? sender, RoutedEventArgs e) =>
    //     ApplyToOriginal(ImageProcessing.BinarizeBernsen);
    //
    // private void OnBinarizeNiblackClicked(object? sender, RoutedEventArgs e) =>
    //     ApplyToOriginal(ImageProcessing.BinarizeNiblack);

    private void ResetZoomOriginal()
    {
        _originalZoomControl.ResetMatrix();
    }

    private void ResetZoomPreview()
    {
        _previewZoomControl.ResetMatrix();
    }
    
    private async void OnBrightnessClicked(object? sender, RoutedEventArgs e)
    {
        var value = await ShowTextInputAsync("Brightness", "Enter brightness offset (-255..255):", "0");
        if (value is null)
            return;

        if (int.TryParse(value, out var offset))
            ApplyToOriginal(img => ImageProcessing.AdjustBrightness(img, offset));
    }

    private async void OnContrastClicked(object? sender, RoutedEventArgs e)
    {
        var value = await ShowTextInputAsync("Contrast", "Enter contrast factor (e.g. 1.0, 1.2, 0.8):", "1.0");
        if (value is null)
            return;

        if (double.TryParse(value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture, out var factor))
            ApplyToOriginal(img => ImageProcessing.AdjustContrast(img, factor));
    }

    private async void OnBinarizeThresholdClicked(object? sender, RoutedEventArgs e)
    {
        if (_originalImage is null)
        {
            return;
        }
        int t = ImageProcessing.OtsuThreshold(_originalImage);
        
        var value = await ShowTextInputAsync("Binarize", "Enter threshold (0..255): - deafult value derived with Otsu method", $"{t}");
        if (value is null)
            return;

        if (int.TryParse(value, out var threshold))
            ApplyToOriginal(img => ImageProcessing.Binarize(img, threshold));
    }
    
    private async void OnCustomKernelClicked(object? sender, RoutedEventArgs e)
    {
        var kernelText = await ShowKernelInputAsync();
        if (kernelText is null)
            return;

        if (ImageProcessing.TryParseKernel(kernelText, out var kernel, out var error))
        {
            ApplyToOriginal(img => ImageProcessing.Convolution(img, kernel));
        }
        else
        {
            await ShowMessageAsync("Kernel error", error);
        }
    }

    private async void OnHistogramClicked(object? sender, RoutedEventArgs e)
    {
        if (_previewImage is null)
            return;

        var hists = ImageProcessing.Histogram(_previewImage);
        var wnd = new HistogramWindow(hists);
        await wnd.ShowDialog<object?>(this);
    }

    private async void OnProjectionsClicked(object? sender, RoutedEventArgs e)
    {
        if (_previewImage is null)
            return;

        var (horizontal, vertical) = ImageProcessing.Projections(_previewImage);
        var wnd = new ProjectionWindow(horizontal, vertical);
        await wnd.ShowDialog<object?>(this);
    }

    private void OnOverwriteClicked(object? sender, RoutedEventArgs e)
    {
        if (_previewImage is null)
            return;

        _originalImage?.Dispose();
        _originalImage = _previewImage.Clone();
        RefreshImageControls();
    }

    private void ApplyToOriginal(Func<Image<Rgba32>, Image<Rgba32>> operation)
    {
        if (_originalImage is null)
            return;

        var result = operation(_originalImage.Clone());
        if (_previewImage is not null)
        {
            _previewImage.Dispose();
        }

        _previewImage = result;
        RefreshPreview();
    }
    

    private void RefreshImageControls()
    {
        RefreshOriginal();
        RefreshPreview();
    }

    private void RefreshOriginal()
    {
        var old = _originalImageControl.Source as Bitmap;
        _originalImageControl.Source = _originalImage is null ? null : BitmapFromImage(_originalImage);
        old?.Dispose();
    }

    private void RefreshPreview()
    {
        var old = _previewImageControl.Source as Bitmap;
        _previewImageControl.Source = _previewImage is null ? null : BitmapFromImage(_previewImage);
        old?.Dispose();
    }

    private static Bitmap BitmapFromImage(Image<Rgba32> image)
    {
        using var ms = new MemoryStream();
        image.SaveAsPng(ms);
        ms.Position = 0;
        return new Bitmap(ms);
    }

    private async Task<string?> ShowTextInputAsync(string title, string prompt, string defaultValue)
    {
        var dlg = new InputDialog
        {
            Title = title,
            Prompt = prompt,
            ValueText = defaultValue,
        };
        return await dlg.ShowDialog<string?>(this);
    }

    private async Task<string?> ShowKernelInputAsync()
    {
        var dlg = new KernelDialog
        {
            Title = "Custom kernel",
        };
        return await dlg.ShowDialog<string?>(this);
    }

    private async Task ShowMessageAsync(string title, string message)
    {
        var dlg = new MessageDialog(title, message);
        await dlg.ShowDialog<object?>(this);
    }
    
    protected override void OnClosing(WindowClosingEventArgs e)
    {
        _originalImage?.Dispose();
        _previewImage?.Dispose();
        (_originalImageControl.Source as Bitmap)?.Dispose();
        (_previewImageControl.Source as Bitmap)?.Dispose();
        base.OnClosing(e);
    }
}