using Dalil_Academy.core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;

namespace DalilAcademy.Core.Service;

public interface IStudentService
{
    Task<PageResult<StudentResponseDto>> GetPageAsync(int page, int pageSize);

    Task<StudentResponseDto> GetByIdAsync(int id);

    Task<StudentResponseDto> CreateAsync(CreateStudentDto dto);

    Task UpdateAsync(int id, UpdateStudentDto dto);

    Task DeleteAsync(int id);

    // Lecture 5 bonus: GET /api/students/{id}/courses
    Task<StudentWithCoursesResponseDto> GetCoursesAsync(int id);
}
