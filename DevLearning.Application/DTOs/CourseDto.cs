using DevLearning.Domain.Entities;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DevLearning.Application.DTOs
{
    public class CourseDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MinLength(3)]
        [MaxLength(256)]
        public string Name { get; set; }

        public ICollection<string> Tags { get; set; }

        [Required(ErrorMessage = "Dificulty is required")]
        public Dificulty Dificulty { get; set; }

        [Required(ErrorMessage = "Current Performance is required")]
        [Range(0, 100, ErrorMessage = "Current Performance must be between 0 and 100")]
        public int CurrentPerformance { get; set; }

        public bool Finished { get; set; }

        [DisplayName("Categories")]
        public int CategoryId { get; set; }
    }
}
