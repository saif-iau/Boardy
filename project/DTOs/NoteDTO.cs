using System.ComponentModel.DataAnnotations;

namespace MyProject.Models
{
    public class NoteDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsPinned { get; set; } = false;
        public int[] TagIds { get; set; } = Array.Empty<int>();
        public TagDto[] Tags { get; set; }

        // Optional single attachment
        public string? AttachmentFileName { get; set; }
        public string? AttachmentFilePath { get; set; }
    }

    public class NoteResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsPinned { get; set; } = false;

        // Tag names instead of IDs
        public List<string> Tags { get; set; } = new();

        public string? AttachmentFileName { get; set; }

        // Either base64 or a generated download URL
        public string? AttachmentBase64 { get; set; }
    }

    public class TagDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Color { get; set; }
    }
}
