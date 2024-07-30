using DevLearning.Application.DTOs;

namespace DevLearning.Application.Interfaces
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetCourses();
        Task<CourseDto> GetCourseById(int id);
        Task Create(CourseDto courseDto);
        Task Update(CourseDto courseDto);
        Task Delete(int id);
        Task<bool> WinMedal(int courseId, int userId);
    }
}
