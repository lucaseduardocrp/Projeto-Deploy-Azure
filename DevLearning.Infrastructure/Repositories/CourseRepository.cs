using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;
using DevLearning.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DevLearning.Infrastructure.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CourseEntity> Create(CourseEntity courseEntity)
        {
            _context.Courses.Add(courseEntity);
            await _context.SaveChangesAsync();
            return courseEntity;
        }

        public async Task<CourseEntity> Delete(CourseEntity courseEntity)
        {
            _context.Courses.Remove(courseEntity);
            await _context.SaveChangesAsync();
            return courseEntity;
        }

        public async Task<CourseEntity> GetCourseById(int id)
        {
            return await _context.Courses.FindAsync(id)
                ?? throw new ArgumentException(nameof(id), "Id can not be null");
        }

        public async Task<IEnumerable<CourseEntity>> GetCourses()
        {
            var sapo = await _context.Courses.ToListAsync();
            return sapo;
        }

        public async Task<CourseEntity> Update(CourseEntity courseEntity)
        {
            _context.Courses.Update(courseEntity);
            await _context.SaveChangesAsync();
            return courseEntity;
        }
    }
}
