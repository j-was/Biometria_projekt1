using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace BiometriaManipulatorObrazu;

public partial class InputDialog : Window
{
    private TextBlock PromptTextGetter => this.FindControl<TextBlock>("PromptText");
    private TextBox ValueBoxGetter => this.FindControl<TextBox>("ValueBox");

    public InputDialog()
    {
        InitializeComponent();
        Opened += (_, _) => ValueBoxGetter.Focus();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public string Prompt
    {
        get => PromptTextGetter.Text ?? string.Empty;
        set => PromptTextGetter.Text = value;
    }

    public string ValueText
    {
        get => ValueBoxGetter.Text ?? string.Empty;
        set => ValueBoxGetter.Text = value;
    }

    private void OnOkClicked(object? sender, RoutedEventArgs e) => Close(ValueBoxGetter.Text);
    private void OnCancelClicked(object? sender, RoutedEventArgs e) => Close(null);
}
