using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevLearning.Application.DTOs.User
{
    public class UserDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [MinLength(3)]
        [MaxLength(30)]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [MinLength(10)]
        [MaxLength(256)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MaxLength(50, ErrorMessage = "Password must have a maximum of 8 characters")]
        [MinLength(8, ErrorMessage = "Passwor must have at least 8 characteres")]
        [NotMapped]
        public string Password { get; set; }

        [MaxLength(256)]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Play chances is required")]
        [Range(0, 10, ErrorMessage = "Chances must be between 0 and 10")]
        public int PlayChances { get; set; }


        [Required(ErrorMessage = "Experience is required")]
        [Range(1, 9999)]
        public int Experience { get; set; }

        [Required(ErrorMessage = "Level is required")]
        [Range(1, 100)]
        public int Level { get; set; }

        [Required(ErrorMessage = "Coffee stack is required")]
        [Range(0, 9999)]
        public int CoffeeStack { get; set; }

        [Required(ErrorMessage = "Medals is required")]
        [Range(0, 9999)]
        public int Medals { get; set; }

        [Required(ErrorMessage = "Score is required")]
        [Range(0, 9999)]
        public int Score { get; set; }
    }
}
