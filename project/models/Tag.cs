using System.ComponentModel.DataAnnotations;

namespace MyProject.Models
{
    public class Tag
    {
        public int Id { get; set; }
        public string Color { get; set; }


        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public ICollection<NoteTag> NoteTags { get; set; } = new List<NoteTag>();
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
