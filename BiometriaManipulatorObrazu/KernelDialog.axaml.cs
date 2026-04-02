using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace BiometriaManipulatorObrazu;

public partial class KernelDialog : Window
{
    private TextBox KernelBoxGetter => this.FindControl<TextBox>("KernelBox");

    public KernelDialog()
    {
        InitializeComponent();
        Opened += (_, _) =>
        {
            KernelBoxGetter.Text =
@"0 -1 0
-1 5 -1
0 -1 0";
            KernelBoxGetter.Focus();
        };
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnOkClicked(object? sender, RoutedEventArgs e) => Close(KernelBoxGetter.Text);
    private void OnCancelClicked(object? sender, RoutedEventArgs e) => Close(null);
}
