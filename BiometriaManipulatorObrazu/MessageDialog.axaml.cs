using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace BiometriaManipulatorObrazu;

public partial class MessageDialog : Window
{
    private TextBlock MessageTextGetter => this.FindControl<TextBlock>("MessageText");

    public MessageDialog()
    {
        InitializeComponent();
    }

    public MessageDialog(string title, string message) : this()
    {
        Title = title;
        MessageTextGetter.Text = message;
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnOkClicked(object? sender, RoutedEventArgs e) => Close(null);
}
