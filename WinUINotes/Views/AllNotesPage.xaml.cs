using System;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

using WinUINotes.Models;

namespace WinUINotes.Views;

/// <summary>
/// Displays all existing notes and allows navigation to NotePage.
/// </summary>
public sealed partial class AllNotesPage : Page
{
    // This model loads note files and exposes them as a bindable collection.
    private AllNotes notesModel = new AllNotes();

    public AllNotesPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Runs when the user clicks the "New note" button.
    /// Navigates to NotePage and passes a new Note object.
    /// </summary>
    private void NewNoteButton_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(NotePage), new Note
        {
            Date = DateTime.Now,
            Text = string.Empty
        });
    }

    /// <summary>
    /// Runs when the user clicks an existing note tile in the ItemsView.
    /// The clicked Note is passed to NotePage so it can be edited.
    /// </summary>
    private void ItemsView_ItemInvoked(ItemsView sender, ItemsViewItemInvokedEventArgs args)
    {
        Frame.Navigate(typeof(NotePage), args.InvokedItem);
    }
}
