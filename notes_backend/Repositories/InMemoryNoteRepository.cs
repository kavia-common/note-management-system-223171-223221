using NotesBackend.Models;

namespace NotesBackend.Repositories
{
    /// <summary>
    /// Thread-safe in-memory implementation of INoteRepository.
    /// </summary>
    public class InMemoryNoteRepository : INoteRepository
    {
        private readonly Dictionary<Guid, Note> _store = new();
        private readonly object _lock = new();

        public IEnumerable<Note> GetAll()
        {
            lock (_lock)
            {
                return _store.Values
                    .OrderByDescending(n => n.UpdatedAt)
                    .ToList();
            }
        }

        public Note? GetById(Guid id)
        {
            lock (_lock)
            {
                _store.TryGetValue(id, out var note);
                return note;
            }
        }

        public Note Add(Note note)
        {
            lock (_lock)
            {
                _store[note.Id] = note;
                return note;
            }
        }

        public Note? Update(Note note)
        {
            lock (_lock)
            {
                if (!_store.ContainsKey(note.Id))
                    return null;

                _store[note.Id] = note;
                return note;
            }
        }

        public bool Delete(Guid id)
        {
            lock (_lock)
            {
                return _store.Remove(id);
            }
        }
    }
}
