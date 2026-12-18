using System.ComponentModel.DataAnnotations;

namespace CapNotesApp.Models
{
    public class LoginModel
    {
        [Required, StringLength(28)]
        public string Username { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

    }
}
