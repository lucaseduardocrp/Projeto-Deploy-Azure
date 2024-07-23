using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DevLearning.Application.DTOs.Question
{
    public class QuestionResponseDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [MinLength(10)]
        [MaxLength(256)]
        public string Title { get; set; }

        [MinLength(10)]
        [MaxLength(256)]
        public string? Subtitle { get; set; }

        [MaxLength(256)]
        [DisplayName("Image")]
        public string? ImageUrl { get; set; }

        public ICollection<AnswerDto> Answers { get; set; }

        [DisplayName("Courses")]
        public int CourseId { get; set; }
    }
}
