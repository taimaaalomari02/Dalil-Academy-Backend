using Dalil_Academy.core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;

namespace DalilAcademy.Core.Repository;

public interface ICourseRepository
{
    Task<PageResult<CourseResponseDto>> GetPageAsync(int page, int pageSize, decimal? minPrice, decimal? maxPrice);//lab7 step4

    Task<Course?> GetByIdAsync(int id);

    Task<Course> CreateAsync(Course course);

    Task UpdateAsync(Course course);
   Task<List<StudentResponseDto>?> GetPaidStudentsAsync(int courseId);
    Task<bool> DeleteAsync(int id);
    Task<int> GetCountAsync();//lab7 step5

}
