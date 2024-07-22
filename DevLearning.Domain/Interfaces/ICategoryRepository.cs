using DevLearning.Domain.Entities;

namespace DevLearning.Domain.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<CategoryEntity>> GetCategories();
        Task<CategoryEntity> GetCategoryById(int id);
        Task<CategoryEntity> Create(CategoryEntity courseEntity);
        Task<CategoryEntity> Update(CategoryEntity courseEntity);
        Task<CategoryEntity> Delete(CategoryEntity courseEntity);
    }
}
