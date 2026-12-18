using CapNotesApp.Models;
using System.Text.Json;

namespace CapNotesApp.Data
{
    public class NotesData
    {

        private readonly string _file;
        private readonly object _lock = new();

        public int NextUserId { get; set; } = 1;
        public int NextNoteId { get; set; } = 1;
        public List<AccountModel> Accounts { get; set; } = new();
        public List<NoteModel> Notes { get; set; } = new();

        public NotesData() => _file = "";

        public NotesData(IWebHostEnvironment env)
        {
            _file = Path.Combine(env.ContentRootPath, "json", "app.json");
            if (File.Exists(_file))
            {
                var loaded = JsonSerializer.Deserialize<NotesData>(File.ReadAllText(_file));
                if (loaded != null)
                {
                    NextUserId = loaded.NextUserId;
                    NextNoteId = loaded.NextNoteId;
                    Accounts = loaded.Accounts;
                    Notes = loaded.Notes;
                }
            }
        }
        
        public void Save()
        {
            lock (_lock)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_file, json);
            }
        }

    }
}
