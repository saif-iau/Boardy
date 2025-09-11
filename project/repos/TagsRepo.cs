using Microsoft.EntityFrameworkCore;
using MyProject.Data;
using MyProject.Models;

namespace MyProject.Repositories
{
    public interface ITagRepository
    {
        Task<IEnumerable<Tag>> GetTagsAsync(int userId);
        Task<Tag?> GetTagByIdAsync(int id, int userId);
        Task<Tag> AddTagAsync(Tag tag);
        Task<Tag?> UpdateTagAsync(Tag tag);
        Task<bool> DeleteTagAsync(int id, int userId);
    }

     public class TagRepository : ITagRepository
    {
        private readonly AppDbContext _context;
        public TagRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tag>> GetTagsAsync(int userId)
        {
            return await _context.Tags.Where(t => t.UserId == userId).ToListAsync();
        }

        public async Task<Tag?> GetTagByIdAsync(int id, int userId)
        {
            return await _context.Tags.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        public async Task<Tag> AddTagAsync(Tag tag)
        {
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return tag;
        }

        public async Task<Tag?> UpdateTagAsync(Tag tag)
        {
            var existing = await _context.Tags.FirstOrDefaultAsync(t => t.Id == tag.Id && t.UserId == tag.UserId);
            if (existing == null) return null;

            existing.Name = tag.Name;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteTagAsync(int id, int userId)
        {
            var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (tag == null) return false;

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
