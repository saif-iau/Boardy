using System.ComponentModel.DataAnnotations;

namespace MyProject.Models
{
     public class Attachment
    {
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; } = string.Empty;

        [Required]
        public string FilePath { get; set; } = string.Empty;

        // Link to Note (one-to-one)
        public int NoteId { get; set; }
        public Note Note { get; set; }
    }
}
