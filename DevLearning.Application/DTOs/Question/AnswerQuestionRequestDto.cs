using System.ComponentModel.DataAnnotations.Schema;

namespace DevLearning.Application.DTOs.Question
{
    public class AnswerQuestionRequestDto
    {
        [NotMapped]
        public int UserId { get; set; }
        
        [NotMapped]
        public int AnswerId { get; set; }
    }
}
