using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;
using DevLearning.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DevLearning.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CategoryEntity> Create(CategoryEntity courseEntity)
        {
            _context.Categories.Add(courseEntity);
            await _context.SaveChangesAsync();
            return courseEntity;
        }

        public async Task<CategoryEntity> Delete(CategoryEntity courseEntity)
        {
            _context.Categories.Remove(courseEntity);
            await _context.SaveChangesAsync();
            return courseEntity;
        }

        public async Task<IEnumerable<CategoryEntity>> GetCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<CategoryEntity> GetCategoryById(int id)
        {
            return await _context.Categories.FindAsync(id)
                ?? throw new ArgumentException(nameof(id), "Id can not be null");
        }

        public async Task<CategoryEntity> Update(CategoryEntity courseEntity)
        {
            _context.Categories.Update(courseEntity);
            await _context.SaveChangesAsync();
            return courseEntity;
        }
    }
}
