using System.ComponentModel.DataAnnotations.Schema;

namespace DevLearning.Application.DTOs.Question
{
    public class AnswerQuestionResponseDto
    {
        [NotMapped]
        public string Message { get; set; } = string.Empty;
        public bool Correct { get; set; }
    }
}
