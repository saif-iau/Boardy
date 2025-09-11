using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using MyProject.Services;

namespace MyProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require JWT auth
    public class NotesController : ControllerBase
    {
        private readonly INotesService _notesService;

        public NotesController(INotesService notesService)
        {
            _notesService = notesService;
        }

        private int GetUserId()
        {
            // Log all claims to console
            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"Claim Type: {claim.Type}, Value: {claim.Value}");
            }

            // Try to extract ID from sub or NameIdentifier
            var userIdClaim =
                User.FindFirst(JwtRegisteredClaimNames.Sub)
                ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                throw new UnauthorizedAccessException("User ID not found in token");

            return int.Parse(userIdClaim.Value);
        }

        // GET: api/Notes
        // GET: api/Notes
        [HttpGet]
        public async Task<IActionResult> GetNotes()
        {
            int userId = GetUserId();
            var notes = await _notesService.GetNotesAsync(userId);

            var result = notes.Select(note => new NoteDto
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                IsPinned = note.IsPinned,
                TagIds = note.NoteTags?.Select(nt => nt.TagId).ToArray() ?? Array.Empty<int>(),
                Tags =
                    note.NoteTags?.Select(nt => new TagDto
                        {
                            Id = nt.Tag.Id,
                            Name = nt.Tag.Name,
                            Color = nt.Tag.Color, // Add other tag properties as needed
                        })
                        .ToArray() ?? Array.Empty<TagDto>(),
                AttachmentFileName = note.Attachment?.FileName,
                AttachmentFilePath = note.Attachment?.FilePath,
            });

            return Ok(result);
        }

        // GET: api/Notes/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNote(int id)
        {
            int userId = GetUserId();
            var note = await _notesService.GetNoteByIdAsync(userId, id);
            if (note == null)
                return NotFound();
            return Ok(note);
        }

        // POST: api/Notes
        [HttpPost]
        public async Task<IActionResult> AddNote([FromBody] NoteDto noteDto)
        {
            int userId = GetUserId();
            var note = await _notesService.AddNoteAsync(userId, noteDto);

            // Map to DTO (manual mapping)
            var result = new NoteDto
            {
                Title = note.Title,
                Content = note.Content,
                IsPinned = note.IsPinned,
                TagIds = note.NoteTags?.Select(nt => nt.TagId).ToArray() ?? Array.Empty<int>(),
                AttachmentFileName = note.Attachment?.FileName,
                AttachmentFilePath = note.Attachment?.FilePath,
            };

            return CreatedAtAction(nameof(GetNote), new { id = note.Id }, result);
        }

        // PUT: api/Notes/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, [FromBody] NoteDto noteDto)
        {
            int userId = GetUserId();
            try
            {
                var note = await _notesService.UpdateNoteAsync(userId, id, noteDto);
                return Ok(note);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // DELETE: api/Notes/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            int userId = GetUserId();
            bool deleted = await _notesService.DeleteNoteAsync(userId, id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
