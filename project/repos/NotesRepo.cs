using Microsoft.EntityFrameworkCore;
using MyProject.Data;
using MyProject.Models;

namespace MyProject.Repositories
{

     public interface INotesRepository
    {
        Task<IEnumerable<Note>> GetNotesAsync(int userId);
        Task<Note?> GetNoteByIdAsync(int userId, int noteId);
        Task<Note> AddNoteAsync(Note note);
        Task<Note> UpdateNoteAsync(Note note);
        Task<bool> DeleteNoteAsync(Note note);
    }
    
    public class NotesRepository : INotesRepository
    {
        private readonly AppDbContext _context;

        public NotesRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Note>> GetNotesAsync(int userId)
        {
            return await _context
                .Notes.Include(n => n.NoteTags)
                .ThenInclude(nt => nt.Tag)
                .Include(n => n.Attachment)
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<Note?> GetNoteByIdAsync(int userId, int noteId)
        {
            return await _context
                .Notes.Include(n => n.NoteTags)
                .ThenInclude(nt => nt.Tag)
                .Include(n => n.Attachment)
                .FirstOrDefaultAsync(n => n.Id == noteId && n.UserId == userId);
        }

        public async Task<Note> AddNoteAsync(Note note)
        {
            _context.Notes.Add(note);
            await _context.SaveChangesAsync();
            return note;
        }

        public async Task<Note> UpdateNoteAsync(Note note)
        {
            _context.Notes.Update(note);
            await _context.SaveChangesAsync();
            return note;
        }

        public async Task<bool> DeleteNoteAsync(Note note)
        {
            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
