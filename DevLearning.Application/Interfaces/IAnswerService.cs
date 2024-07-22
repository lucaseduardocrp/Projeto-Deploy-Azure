using DevLearning.Application.DTOs;
using DevLearning.Domain.Entities;

namespace DevLearning.Application.Interfaces
{
    public interface IAnswerService
    {
        Task<IEnumerable<AnswerDto>> GetAnswers();
        Task<AnswerDto> GetAnswerById(int id);
        Task Create(AnswerDto answerDto);
        Task Update(AnswerDto answerDto);
        Task Delete(int id);
    }
}
