using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;
using DevLearning.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DevLearning.Infrastructure.Repositories
{
    public class QuestionRepository : IQuestionRepository
    {
        ApplicationDbContext _context;

        public QuestionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<QuestionEntity> Create(QuestionEntity questionEntity)
        {
            _context.Questions.Add(questionEntity);
            await _context.SaveChangesAsync();
            return questionEntity;
        }

        public async Task<QuestionEntity> Delete(QuestionEntity questionEntity)
        {
            _context.Questions.Remove(questionEntity);
            await _context.SaveChangesAsync();
            return questionEntity;
        }

        public async Task<QuestionEntity?> GetQuestionById(int id)
        {
            return await _context.Questions.Include(x => x.Answers).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<QuestionEntity>> GetQuestions()
        {
            return await _context.Questions.Include(x => x.Answers).ToListAsync();
        }

        public async Task<QuestionEntity> Update(QuestionEntity questionEntity)
        {
            _context.Questions.Update(questionEntity);
            await _context.SaveChangesAsync();
            return questionEntity;
        }
    }
}
