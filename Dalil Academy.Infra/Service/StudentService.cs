using Dalil_Academy.core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using FluentValidation;

namespace DalilAcademy.Infra.Service;

public class StudentService(
    IStudentRepository studentRepository,
    IValidator<CreateStudentDto> createValidator,
    IValidator<UpdateStudentDto> updateValidator)
    : IStudentService
{
    public Task<PageResult<StudentResponseDto>> GetPageAsync(int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50); 
        return studentRepository.GetPageAsync(page, pageSize);
    }


    public async Task<StudentResponseDto> GetByIdAsync(int id)
    {
        var student = await studentRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Student {id} was not found.");  //for 404

        return student.ToDto();
    }

    public async Task<StudentResponseDto> CreateAsync(CreateStudentDto dto)
    {
        await createValidator.ValidateAndThrowAsync(dto);                    //for  400

        var student = dto.ToEntity();
        var created = await studentRepository.CreateAsync(student);         // duplicate email-409

        return created.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateStudentDto dto)
    {
        await updateValidator.ValidateAndThrowAsync(dto);  //for  400

        var student = await studentRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Student {id} was not found.");  //for  404

        student.UpdateFromDto(dto);

        await studentRepository.UpdateAsync(student);     // duplicate email -409
    }

    public async Task DeleteAsync(int id)
    {
        if (!await studentRepository.DeleteAsync(id))
            throw new NotFoundException($"Student {id} was not found.");     //  404
    }

    // Lecture 5 bonus
    public async Task<StudentWithCoursesResponseDto> GetCoursesAsync(int id)
    {
        var student = await studentRepository.GetWithCoursesAsync(id)
            ?? throw new NotFoundException($"Student {id} was not found.");

        var courses = student.Enrollments
            .Where(e => e.Course is not null)
            .Select(e => e.Course!.ToDto())
            .ToList();

        return new StudentWithCoursesResponseDto(
            student.Id,
            student.FullName,
            student.Email,
            courses
        );
    }

}
