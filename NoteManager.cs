using System.Collections.Generic;
using System.IO;
using System.Xml;
using Newtonsoft.Json;

namespace NoterAppGUI
{
    public class NoteManager
    {
        private readonly List<Note> notes;
        private const string FileName = "notes.json";

        public NoteManager()
        {
            notes = LoadNotes();
        }

        public List<Note> GetNotes() => notes;

        public void AddNote(Note note)
        {
            note.Id = notes.Count > 0 ? notes[notes.Count - 1].Id + 1 : 1;
            note.CreatedAt = System.DateTime.Now;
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
            File.WriteAllText(FileName, JsonConvert.SerializeObject(notes, Newtonsoft.Json.Formatting.Indented));
        }

        public List<Note> LoadNotes()
        {
            if (File.Exists(FileName))
            {
                var json = File.ReadAllText(FileName);
                return JsonConvert.DeserializeObject<List<Note>>(json);
            }
            return new List<Note>();
        }
    }
}