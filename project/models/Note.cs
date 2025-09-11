using System.ComponentModel.DataAnnotations;

namespace MyProject.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public bool IsPinned { get; set; } = false;

        public int UserId { get; set; }
        public User User { get; set; }

        public Attachment? Attachment { get; set; }
        public ICollection<NoteTag> NoteTags { get; set; } = new List<NoteTag>();

    }
}
