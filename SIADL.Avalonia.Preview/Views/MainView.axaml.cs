using Avalonia.Controls;
using Avalonia.Interactivity;
using SIADL.Avalonia.Dialogs;

namespace SIADL.Avalonia.Preview.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    private async void ShowMessageDialog(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner) return;

        var dialog = new MessageDialog("Save changes?", showYes: true, showNo: true,
            showCancel: true, defaultButton: DefaultButton.Yes);
        await dialog.ShowDialog(owner);
    }

    private async void ShowTextInputDialog(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner) return;

        var dialog = new TextInputDialog("Enter some text", "Hello world");
        await dialog.ShowDialog(owner);
    }
}
