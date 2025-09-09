using System.ComponentModel.DataAnnotations;

namespace StudyApp.Data.Entities
{
    public class Lesson
    {
        public Guid Id { get; set; }

        [Required, MinLength(3, ErrorMessage = "Title must have at least 3 characters.")]
        [RegularExpression(@"^[A-Z].*", ErrorMessage = "Title must start with a capital letter.")]
        public string Title { get; set; }

        [Url]
        public string? ImageUrl { get; set; }

        [Url]
        public string? PdfUrl { get; set; }

        public string? Content { get; set; }
        public string? Author { get; set; }

        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; }

        public DateTime CreatedAt { get; set; }


    }
}
