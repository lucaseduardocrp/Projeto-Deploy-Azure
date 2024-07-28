using DevLearning.Domain.Entities;

namespace DevLearning.Domain.Interfaces
{
    public interface ICourseRepository
    {
        Task<IEnumerable<CourseEntity>> GetCourses();
        Task<CourseEntity> GetCourseById(int id);
        Task<CourseEntity> Create(CourseEntity courseEntity);
        Task<CourseEntity> Update(CourseEntity courseEntity);
        Task<CourseEntity> Delete(CourseEntity courseEntity);
        Task<bool> CheckCoursePerformance(int id);
    }
}
