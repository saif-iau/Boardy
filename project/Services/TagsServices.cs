using MyProject.Models;
using MyProject.Repositories;

namespace MyProject.Services
{
    public interface ITagService
    {
        Task<IEnumerable<Tag>> GetTagsAsync(int userId);
        Task<Tag?> GetTagByIdAsync(int id, int userId);
        Task<Tag> AddTagAsync(int userId, string name);
        Task<Tag?> UpdateTagAsync(int userId, int id, string name);
        Task<bool> DeleteTagAsync(int userId, int id);
    }

    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public Task<IEnumerable<Tag>> GetTagsAsync(int userId) =>
            _tagRepository.GetTagsAsync(userId);

        public Task<Tag?> GetTagByIdAsync(int id, int userId) =>
            _tagRepository.GetTagByIdAsync(id, userId);

        public Task<Tag> AddTagAsync(int userId, string name)
        {
            var tag = new Tag { Name = name, UserId = userId };
            return _tagRepository.AddTagAsync(tag);
        }

        public async Task<Tag?> UpdateTagAsync(int userId, int id, string name)
        {
            var tag = new Tag
            {
                Id = id,
                Name = name,
                UserId = userId,
            };
            return await _tagRepository.UpdateTagAsync(tag);
        }

        public Task<bool> DeleteTagAsync(int userId, int id) =>
            _tagRepository.DeleteTagAsync(id, userId);
    }
}
