using System;
using System.Threading.Tasks;

using Windows.Storage;

namespace WinUINotes.Models;

/// <summary>
/// Represents one note file on disk.
/// This model knows:
/// - its file name
/// - its text
/// - its created date
/// - how to save and delete itself
/// </summary>
public class Note
{
    // Notes are stored in the app's local folder.
    private StorageFolder storageFolder = ApplicationData.Current.LocalFolder;

    // File name used when saving the note.
    public string Filename { get; set; }

    // User-entered note text.
    public string Text { get; set; }

    // Date shown in the UI for the note.
    public DateTime Date { get; set; }

    public Note()
    {
        // Create a unique filename for new notes.
        Filename = "notes" + DateTime.Now.ToBinary().ToString() + ".txt";

        // Default values used when creating a new note.
        Text = string.Empty;
        Date = DateTime.Now;
    }

    /// <summary>
    /// Saves the note text to a file in local app storage.
    /// If the file does not exist yet, it is created first.
    /// </summary>
    public async Task SaveAsync()
    {
        StorageFile noteFile = (StorageFile)await storageFolder.TryGetItemAsync(Filename);

        if (noteFile is null)
        {
            noteFile = await storageFolder.CreateFileAsync(
                Filename,
                CreationCollisionOption.ReplaceExisting);
        }

        await FileIO.WriteTextAsync(noteFile, Text);
    }

    /// <summary>
    /// Deletes the file for this note if it exists.
    /// </summary>
    public async Task DeleteAsync()
    {
        StorageFile noteFile = (StorageFile)await storageFolder.TryGetItemAsync(Filename);

        if (noteFile is not null)
        {
            await noteFile.DeleteAsync();
        }
    }
}
