using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DevLearning.API.Models
{
    public class UserRegisterDto
    {
        [JsonIgnore]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [MaxLength(50, ErrorMessage = "Password must have a maximum of 8 characters")]
        [MinLength(8, ErrorMessage = "Passwor must have at least 8 characteres")]
        [NotMapped]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "Passwords don't match")]
        [NotMapped]
        public string ConfirmPassword { get; set; }

    }
}
