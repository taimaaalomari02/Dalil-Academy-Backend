using Dalil_Academy.core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;

namespace DalilAcademy.Core.Service;

// Lecture 6: the service speaks DTOs and throws exceptions instead of returning null/bool
public interface ICourseService
{
    Task<PageResult<CourseResponseDto>> GetPageAsync(int page, int pageSize, decimal? minPrice, decimal? maxPrice);
    Task<CourseResponseDto> GetByIdAsync(int id);

    Task<CourseResponseDto> CreateAsync(CreateCourseDto dto);

    Task UpdateAsync(int id, UpdateCourseDto dto);
    Task<List<StudentResponseDto>> GetPaidStudentsAsync(int courseId);

    Task DeleteAsync(int id);
    Task<int> GetCountAsync();//lab7 step 5

}
