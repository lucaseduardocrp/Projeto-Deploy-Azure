using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;
using DevLearning.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DevLearning.Infrastructure.Repositories
{
    public class AnswerRepository : IAnswerRepository
    {
        ApplicationDbContext _context;

        public AnswerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AnswerEntity> Create(AnswerEntity answerEntity)
        {
            _context.Answers.Add(answerEntity);
            await _context.SaveChangesAsync();
            return answerEntity;
        }

        public async Task<AnswerEntity> Delete(AnswerEntity answerEntity)
        {
            _context.Answers.Remove(answerEntity);
            await _context.SaveChangesAsync();
            return answerEntity;
        }

        public async Task<AnswerEntity> GetAnswerById(int id)
        {
            return await _context.Answers.FindAsync(id)
                ?? throw new ArgumentException(nameof(id), "Id can not be null");
        }

        public async Task<IEnumerable<AnswerEntity>> GetAnswers()
        {
            return await _context.Answers.ToListAsync();
        }

        public async Task<AnswerEntity> Update(AnswerEntity answerEntity)
        {
            _context.Answers.Update(answerEntity);
            await _context.SaveChangesAsync();
            return answerEntity;
        }
    }
}
