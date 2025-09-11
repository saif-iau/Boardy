using MyProject.Models;
using MyProject.Repositories;

namespace MyProject.Services
{
    public interface INotesService
    {
        Task<IEnumerable<Note>> GetNotesAsync(int userId);
        Task<Note> AddNoteAsync(int userId, NoteDto noteDto);
        Task<Note?> GetNoteByIdAsync(int userId, int noteId);
        Task<Note> UpdateNoteAsync(int userId, int noteId, NoteDto noteDto);
        Task<bool> DeleteNoteAsync(int userId, int noteId);
    }

    public class NotesService : INotesService
    {
        private readonly INotesRepository _notesRepository;

        public NotesService(INotesRepository notesRepository)
        {
            _notesRepository = notesRepository;
        }

        // Get all notes for a user
        public async Task<IEnumerable<Note>> GetNotesAsync(int userId)
        {
            return await _notesRepository.GetNotesAsync(userId);
        }

        // Get a single note by id
        public async Task<Note?> GetNoteByIdAsync(int userId, int noteId)
        {
            return await _notesRepository.GetNoteByIdAsync(userId, noteId);
        }

        // Add a new note
        public async Task<Note> AddNoteAsync(int userId, NoteDto noteDto)
        {
            var note = new Note
            {
                Title = noteDto.Title,
                Content = noteDto.Content,
                IsPinned = noteDto.IsPinned,
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            // Add tags if any
            if (noteDto.TagIds.Any())
            {
                note.NoteTags = noteDto
                    .TagIds.Select(tagId => new NoteTag { TagId = tagId })
                    .ToList();
            }

            // Add single attachment if provided
            if (
                !string.IsNullOrEmpty(noteDto.AttachmentFileName)
                && !string.IsNullOrEmpty(noteDto.AttachmentFilePath)
            )
            {
                note.Attachment = new Attachment
                {
                    FileName = noteDto.AttachmentFileName,
                    FilePath = noteDto.AttachmentFilePath,
                };
            }

            return await _notesRepository.AddNoteAsync(note);
        }

        // Update an existing note
        public async Task<Note> UpdateNoteAsync(int userId, int noteId, NoteDto noteDto)
        {
            var note = await _notesRepository.GetNoteByIdAsync(userId, noteId);
            if (note == null)
                throw new Exception("Note not found");

            note.Title = noteDto.Title;
            note.Content = noteDto.Content;
            note.IsPinned = noteDto.IsPinned;
            note.UpdatedAt = DateTime.UtcNow;

            // Update tags: remove old, add new
            note.NoteTags.Clear();
            if (noteDto.TagIds.Any())
            {
                note.NoteTags = noteDto
                    .TagIds.Select(tagId => new NoteTag { TagId = tagId, NoteId = noteId })
                    .ToList();
            }

            // Update single attachment
            if (
                !string.IsNullOrEmpty(noteDto.AttachmentFileName)
                && !string.IsNullOrEmpty(noteDto.AttachmentFilePath)
            )
            {
                if (note.Attachment != null)
                {
                    // Replace existing
                    note.Attachment.FileName = noteDto.AttachmentFileName;
                    note.Attachment.FilePath = noteDto.AttachmentFilePath;
                }
                else
                {
                    // Add new
                    note.Attachment = new Attachment
                    {
                        FileName = noteDto.AttachmentFileName,
                        FilePath = noteDto.AttachmentFilePath,
                    };
                }
            }
            else
            {
                // Remove attachment if DTO doesn't provide
                if (note.Attachment != null)
                {
                    note.Attachment = null;
                }
            }

            return await _notesRepository.UpdateNoteAsync(note);
        }

        // Delete a note
        public async Task<bool> DeleteNoteAsync(int userId, int noteId)
        {
            var note = await _notesRepository.GetNoteByIdAsync(userId, noteId);
            if (note == null)
                return false;

            return await _notesRepository.DeleteNoteAsync(note);
        }
    }
}
