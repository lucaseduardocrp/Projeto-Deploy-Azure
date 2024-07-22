using AutoMapper;
using DevLearning.Application.DTOs;
using DevLearning.Application.Interfaces;
using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;

namespace DevLearning.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public CourseService(ICourseRepository courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task Create(CourseDto courseDto)
        {
            var courseEntity = _mapper.Map<CourseEntity>(courseDto);
            await _courseRepository.Create(courseEntity);
        }

        public async Task Delete(int id)
        {
            var courseEntity = await _courseRepository.GetCourseById(id);
            await _courseRepository.Delete(courseEntity);
        }

        public async Task<CourseDto> GetCourseById(int id)
        {
            var courseEntity = await _courseRepository.GetCourseById(id);
            return _mapper.Map<CourseDto>(courseEntity);
        }

        public async Task<IEnumerable<CourseDto>> GetCourses()
        {
            var courseEntity = await _courseRepository.GetCourses();
            return _mapper.Map<IEnumerable<CourseDto>>(courseEntity);
        }

        public async Task Update(CourseDto courseDto)
        {
            var courseEntity = _mapper.Map<CourseEntity>(courseDto);
            await _courseRepository.Update(courseEntity);
        }
    }
}
