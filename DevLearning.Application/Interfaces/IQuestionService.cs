using DevLearning.Application.DTOs;

namespace DevLearning.Application.Interfaces
{
    public interface IQuestionService
    {
        Task<IEnumerable<QuestionDto>> GetQuestions();
        Task<QuestionDto> GetQuestionById(int id);
        Task Create(QuestionDto questionDto);
        Task Update(QuestionDto questionDto);
        Task Delete(int id);
    }
}
