using DevLearning.Application.DTOs.Question;

namespace DevLearning.Application.Interfaces
{
    public interface IQuestionService
    {
        Task<IEnumerable<QuestionResponseDto>> GetQuestions();
        Task<QuestionResponseDto> GetQuestionById(int id);
        Task Create(QuestionDto questionDto);
        Task Update(QuestionDto questionDto);
        Task<QuestionResponseDto> Delete(int id);
    }
}
