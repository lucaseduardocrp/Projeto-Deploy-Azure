using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DevLearning.Application.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MinLength(3)]
        [MaxLength(40)]
        [DisplayName("Name")]
        public string Name { get; set; }
    }
}
