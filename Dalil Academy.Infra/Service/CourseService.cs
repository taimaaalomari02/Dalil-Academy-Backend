using Dalil_Academy.core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using FluentValidation;

namespace DalilAcademy.Infra.Service;

public class CourseService(
    ICourseRepository courseRepository,
    IValidator<CreateCourseDto> createValidator,
    IValidator<UpdateCourseDto> updateValidator)
    : ICourseService
{
    public Task<PageResult<CourseResponseDto>> GetPageAsync(int page, int pageSize, decimal? minPrice, decimal? maxPrice)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);
        return courseRepository.GetPageAsync(page, pageSize, minPrice, maxPrice);
    }

    public async Task<CourseResponseDto> GetByIdAsync(int id)
    {
        var course = await courseRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Course {id} was not found.");//for 404 

        return course.ToDto();
    }

    public async Task<CourseResponseDto> CreateAsync(CreateCourseDto dto)
    {
        await createValidator.ValidateAndThrowAsync(dto); //for  400

        var course = dto.ToEntity();
        var created = await courseRepository.CreateAsync(course);// duplicate title =>409

        return created.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateCourseDto dto)
    {
        await updateValidator.ValidateAndThrowAsync(dto);                    //for 400

        var course = await courseRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Course {id} was not found.");   //for 404

        course.UpdateFromDto(dto);

        await courseRepository.UpdateAsync(course);                         // duplicate title 409
    }

    public async Task DeleteAsync(int id)
    {
        if (!await courseRepository.DeleteAsync(id))
            throw new NotFoundException($"Course {id} was not found.");      //for 404
    }
    //lab7 step 5
    public async Task<int> GetCountAsync()
    {
        return await courseRepository.GetCountAsync();
    }
    public async Task<List<StudentResponseDto>> GetPaidStudentsAsync(int courseId)
    {
        return await courseRepository.GetPaidStudentsAsync(courseId)
            ?? throw new NotFoundException($"Course {courseId} was not found.");
    }


}
