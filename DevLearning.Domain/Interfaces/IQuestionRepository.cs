using DevLearning.Domain.Entities;

namespace DevLearning.Domain.Interfaces
{
    public interface IQuestionRepository
    {
        Task<IEnumerable<QuestionEntity>> GetQuestions();
        Task<QuestionEntity?> GetQuestionById(int id);
        Task<QuestionEntity> Create(QuestionEntity questionEntity);
        Task<QuestionEntity> Update(QuestionEntity questionEntity);
        Task<QuestionEntity> Delete(QuestionEntity questionEntity);
        Task<bool> CheckAnswer(int questionId, string answer);
    }
}
