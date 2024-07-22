using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DevLearning.Application.DTOs
{
    public class AnswerDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The answer field is required")]
        [MaxLength(256)]
        [DisplayName("Answer")]
        public string Answer { get; set; }

        [Required(ErrorMessage = "Requires only one correct answer")]
        [DisplayName("Correct")]
        public bool Correct { get; set; }

        [DisplayName("Questions")]
        public int QuestionId { get; set; }
    }
}
