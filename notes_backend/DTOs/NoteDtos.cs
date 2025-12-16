using System.ComponentModel.DataAnnotations;

namespace NotesBackend.DTOs
{
    /// <summary>
    /// Request payload for creating a note.
    /// </summary>
    public class CreateNoteRequest
    {
        [Required(ErrorMessage = "Title is required.")]
        [MinLength(1, ErrorMessage = "Title cannot be empty.")]
        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// Request payload for updating a note.
    /// </summary>
    public class UpdateNoteRequest
    {
        [Required(ErrorMessage = "Title is required.")]
        [MinLength(1, ErrorMessage = "Title cannot be empty.")]
        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// Response model for returning a note to clients.
    /// </summary>
    public class NoteResponse
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
