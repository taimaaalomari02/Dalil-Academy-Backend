using Dalil_Academy.core.DTOs;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;

namespace DalilAcademy.Core.Repository;

public interface IStudentRepository
{
    Task<PageResult<StudentResponseDto>> GetPageAsync(int page, int pageSize);

    Task<Student?> GetByIdAsync(int id);

    Task<Student?> GetByUserIdAsync(int userId);
    Task<Student?> GetWithCoursesAsync(int id);

    Task<Student> CreateAsync(Student student);

    Task UpdateAsync(Student student);

    Task<bool> DeleteAsync(int id);
}
