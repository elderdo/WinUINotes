using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUINotes;

/// <summary>
/// The app's main window. It contains the Frame that hosts the pages.
/// </summary>
public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Extend app content into the title bar area so we can use a custom title bar.
        ExtendsContentIntoTitleBar = true;

        // Tell WinUI that the AppTitleBar element in XAML should act as the title bar.
        SetTitleBar(AppTitleBar);
    }
}
