using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SIADL.Avalonia.Dialogs;

public partial class TextInputDialog : Window
{
    public TextInputDialog()
    {
        InitializeComponent();
    }

    public TextInputDialog(string prompt, string? initialText = null) : this()
    {
        PromptTextBlock.Text = prompt;
        InputTextBox.Text = initialText;
        Opened += (_, _) => InputTextBox.Focus();
    }

    private void OK_Click(object? sender, RoutedEventArgs e) => Close(InputTextBox.Text);

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(null);
}
