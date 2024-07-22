using AutoMapper;
using DevLearning.Application.DTOs;
using DevLearning.Application.Interfaces;
using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;

namespace DevLearning.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task Create(CategoryDto categoryDto)
        {
            var categoryEntity = _mapper.Map<CategoryEntity>(categoryDto);
            await _categoryRepository.Create(categoryEntity);
        }

        public async Task Delete(int id)
        {
            var categoryEntity = await _categoryRepository.GetCategoryById(id);
            await _categoryRepository.Delete(categoryEntity);
        }

        public async Task<IEnumerable<CategoryDto>> GetCategories()
        {
            var categoryEntity = await _categoryRepository.GetCategories();
            return _mapper.Map<IEnumerable<CategoryDto>>(categoryEntity);
        }

        public async Task<CategoryDto> GetCategoryById(int id)
        {
            var categoryEntity = await _categoryRepository.GetCategoryById(id);
            return _mapper.Map<CategoryDto>(categoryEntity);
        }

        public async Task Update(CategoryDto categoryDto)
        {
            var categoryEntity = _mapper.Map<CategoryEntity>(categoryDto);
            await _categoryRepository.Update(categoryEntity);
        }
    }
}
