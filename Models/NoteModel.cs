using System.ComponentModel.DataAnnotations;

namespace CapNotesApp.Models
{
    public class NoteModel
    {

        public int? Id { get; set; }

        public string Username { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Content { get; set; } = string.Empty;

        public IFormFile? Image {  get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public DateTime CreatedUTC { get; set; } = DateTime.UtcNow;

    }
}
