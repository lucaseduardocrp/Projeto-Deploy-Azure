using DevLearning.Application.DTOs;

namespace DevLearning.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetCategories();
        Task<CategoryDto> GetCategoryById(int id);
        Task Create(CategoryDto categoryDto);
        Task Update(CategoryDto categoryDto);
        Task Delete(int id);
    }
}
