using Microsoft.AspNetCore.Mvc;
using NotesBackend.DTOs;
using NotesBackend.Models;
using NotesBackend.Repositories;

namespace NotesBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class NotesController : ControllerBase
    {
        private readonly INoteRepository _repository;
        private readonly ILogger<NotesController> _logger;

        public NotesController(INoteRepository repository, ILogger<NotesController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Create a new note.
        /// </summary>
        /// <param name="request">The note data to create.</param>
        /// <returns>The created note.</returns>
        /// <response code="201">Returns the created note.</response>
        /// <response code="400">If the input is invalid.</response>
        // PUBLIC_INTERFACE
        [HttpPost]
        [ProducesResponseType(typeof(NoteResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public ActionResult<NoteResponse> Create([FromBody] CreateNoteRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var now = DateTime.UtcNow;
            var note = new Note
            {
                Id = Guid.NewGuid(),
                Title = request.Title.Trim(),
                Content = request.Content ?? string.Empty,
                CreatedAt = now,
                UpdatedAt = now
            };

            var created = _repository.Add(note);
            var response = ToResponse(created);

            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        /// <summary>
        /// Get all notes.
        /// </summary>
        /// <returns>List of notes.</returns>
        /// <response code="200">Returns the list of notes.</response>
        // PUBLIC_INTERFACE
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<NoteResponse>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<NoteResponse>> GetAll()
        {
            var items = _repository.GetAll().Select(ToResponse);
            return Ok(items);
        }

        /// <summary>
        /// Get a note by its id.
        /// </summary>
        /// <param name="id">The note id.</param>
        /// <returns>The note if found.</returns>
        /// <response code="200">Returns the note.</response>
        /// <response code="404">If the note is not found.</response>
        // PUBLIC_INTERFACE
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(NoteResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<NoteResponse> GetById([FromRoute] Guid id)
        {
            var note = _repository.GetById(id);
            if (note is null)
            {
                return NotFound(new { message = "Note not found." });
            }

            return Ok(ToResponse(note));
        }

        /// <summary>
        /// Update an existing note.
        /// </summary>
        /// <param name="id">The note id.</param>
        /// <param name="request">The updated note data.</param>
        /// <returns>The updated note.</returns>
        /// <response code="200">Returns the updated note.</response>
        /// <response code="400">If the input is invalid.</response>
        /// <response code="404">If the note is not found.</response>
        // PUBLIC_INTERFACE
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(NoteResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<NoteResponse> Update([FromRoute] Guid id, [FromBody] UpdateNoteRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var existing = _repository.GetById(id);
            if (existing is null)
            {
                return NotFound(new { message = "Note not found." });
            }

            existing.Title = request.Title.Trim();
            existing.Content = request.Content ?? string.Empty;
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = _repository.Update(existing);
            if (updated is null)
            {
                return NotFound(new { message = "Note not found." });
            }

            return Ok(ToResponse(updated));
        }

        /// <summary>
        /// Delete a note.
        /// </summary>
        /// <param name="id">The note id.</param>
        /// <response code="204">Deleted successfully.</response>
        /// <response code="404">If the note is not found.</response>
        // PUBLIC_INTERFACE
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete([FromRoute] Guid id)
        {
            var deleted = _repository.Delete(id);
            if (!deleted)
            {
                return NotFound(new { message = "Note not found." });
            }

            return NoContent();
        }

        private static NoteResponse ToResponse(Note note) => new NoteResponse
        {
            Id = note.Id,
            Title = note.Title,
            Content = note.Content,
            CreatedAt = note.CreatedAt,
            UpdatedAt = note.UpdatedAt
        };
    }
}
