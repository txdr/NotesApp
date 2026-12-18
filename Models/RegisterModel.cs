using System.ComponentModel.DataAnnotations;

namespace CapNotesApp.Models
{
    public class RegisterModel
    {

        [Required, StringLength(64, MinimumLength = 3)]
        // This regex allows anything inbetween the square brackets, so a-z lowercase, A-Z uppercase, 0-9, and _. Anything else will trigger the error message.
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Letters, numbers and underscores only.")]
        public string UserName { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

    }
}
