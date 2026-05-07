using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

using Windows.Storage;

namespace WinUINotes.Models;

/// <summary>
/// View-model-like class that loads all saved note files and exposes them
/// as a collection for binding in AllNotesPage.
/// </summary>
public class AllNotes
{
    // ObservableCollection automatically updates the UI when items are added.
    public ObservableCollection<Note> Notes { get; set; } =
        new ObservableCollection<Note>();

    public AllNotes()
    {
        // Load existing notes as soon as the model is created.
        LoadNotes();
    }

    /// <summary>
    /// Loads all note files from the app's local folder.
    /// </summary>
    public async void LoadNotes()
    {
        Notes.Clear();

        // This is the app-specific storage folder.
        StorageFolder storageFolder = ApplicationData.Current.LocalFolder;

        await GetFilesInFolderAsync(storageFolder);
    }

    /// <summary>
    /// Walks through a folder and any subfolders, turning files into Note objects.
    /// </summary>
    private async Task GetFilesInFolderAsync(StorageFolder folder)
    {
        IReadOnlyList<IStorageItem> storageItems = await folder.GetItemsAsync();

        foreach (IStorageItem item in storageItems)
        {
            if (item.IsOfType(StorageItemTypes.Folder))
            {
                // If a subfolder exists, recurse into it.
                await GetFilesInFolderAsync((StorageFolder)item);
            }
            else if (item.IsOfType(StorageItemTypes.File))
            {
                // Turn each file into a Note model for display in the UI.
                StorageFile file = (StorageFile)item;

                Note note = new Note()
                {
                    Filename = file.Name,
                    Text = await FileIO.ReadTextAsync(file),
                    Date = file.DateCreated.DateTime
                };

                Notes.Add(note);
            }
        }
    }
}
