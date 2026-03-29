using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace NoterAppGUI
{
    public class NoteManager
    {
        private List<Note> notes;
        private readonly string filePath;

        public NoteManager()
        {
            filePath = GetNotesFilePath();
            notes = LoadNotes();
        }

        private static string GetNotesFilePath()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appDir = Path.Combine(appData, "NoterApp");
            Directory.CreateDirectory(appDir);
            return Path.Combine(appDir, "notes.json");
        }

        public List<Note> GetNotes() => notes;

        public void AddNote(Note note)
        {
            note.Id = notes.Count > 0 ? notes[notes.Count - 1].Id + 1 : 1;
            note.CreatedAt = DateTime.Now;
            notes.Add(note);
            SaveNotes();
        }

        public void UpdateNote(Note updatedNote)
        {
            var note = notes.Find(n => n.Id == updatedNote.Id);
            if (note != null)
            {
                note.Title = updatedNote.Title;
                note.Content = updatedNote.Content;
                note.UpdatedAt = DateTime.Now;
                SaveNotes();
            }
        }

        public void DeleteNote(int id)
        {
            notes.RemoveAll(n => n.Id == id);
            SaveNotes();
        }

        public void SaveNotes()
        {
            try
            {
                File.WriteAllText(filePath, JsonConvert.SerializeObject(notes, Formatting.Indented));
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Failed to save notes: {ex.Message}", "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public List<Note> LoadNotes()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    var json = File.ReadAllText(filePath);
                    return JsonConvert.DeserializeObject<List<Note>>(json) ?? new List<Note>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load notes: {ex.Message}", "Load Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return new List<Note>();
        }
    }
}
