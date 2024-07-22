using DevLearning.Domain.Entities;

namespace DevLearning.Domain.Interfaces
{
    public interface IAnswerRepository
    {
        Task<IEnumerable<AnswerEntity>> GetAnswers();
        Task<AnswerEntity> GetAnswerById(int id);
        Task<AnswerEntity> Create(AnswerEntity answerEntity);
        Task<AnswerEntity> Update(AnswerEntity answerEntity);
        Task<AnswerEntity> Delete(AnswerEntity answerEntity);
    }
}
