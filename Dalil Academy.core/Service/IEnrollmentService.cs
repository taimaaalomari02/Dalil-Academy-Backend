using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Enrollments;

namespace DalilAcademy.Core.Service;

public interface IEnrollmentService
{
    Task<List<EnrollmentResponseDto>> GetAllAsync();
    Task<EnrollmentResponseDto> GetByIdAsync(int id);
    Task<List<CourseResponseDto>> GetMyCoursesAsync(string studentEmail);
    Task<EnrollmentResponseDto> EnrollAsync(int studentId, int courseId);
    Task UpdateAsync(int id, UpdateEnrollmentDto dto);
    Task DeleteAsync(int id);
}
