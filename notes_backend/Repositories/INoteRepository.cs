using NotesBackend.Models;

namespace NotesBackend.Repositories
{
    /// <summary>
    /// Abstraction for persisting and retrieving notes.
    /// </summary>
    public interface INoteRepository
    {
        // PUBLIC_INTERFACE
        IEnumerable<Note> GetAll();

        // PUBLIC_INTERFACE
        Note? GetById(Guid id);

        // PUBLIC_INTERFACE
        Note Add(Note note);

        // PUBLIC_INTERFACE
        Note? Update(Note note);

        // PUBLIC_INTERFACE
        bool Delete(Guid id);
    }
}
