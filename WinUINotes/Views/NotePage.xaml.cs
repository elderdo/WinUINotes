using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

using WinUINotes.Models;

namespace WinUINotes.Views;

/// <summary>
/// Displays one note for editing.
/// This page is used for both:
/// - creating a new note
/// - editing an existing note
/// </summary>
public sealed partial class NotePage : Page
{
    // The current note being edited on this page.
    private Note? noteModel;

    public NotePage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Called whenever navigation brings the app to this page.
    /// If a Note was passed in, edit it.
    /// If not, create a new one.
    /// </summary>
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is Note note)
        {
            // Editing an existing note.
            noteModel = note;
        }
        else
        {
            // Creating a new note.
            noteModel = new Note();
        }

        // x:Bind bindings do not automatically re-read fields after navigation,
        // so refresh the bindings after noteModel is assigned.
        Bindings.Update();
    }

    /// <summary>
    /// Saves the current note to local storage, then returns to the notes list.
    /// </summary>
    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (noteModel is not null)
        {
            await noteModel.SaveAsync();
            Frame.GoBack();
        }
    }

    /// <summary>
    /// Deletes the current note file, then returns to the notes list.
    /// </summary>
    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (noteModel is not null)
        {
            await noteModel.DeleteAsync();
        }

        if (Frame.CanGoBack == true)
        {
            Frame.GoBack();
        }
    }
}
