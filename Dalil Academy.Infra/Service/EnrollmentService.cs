using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;

namespace DalilAcademy.Infra.Service;

public class EnrollmentService(
    IStudentRepository students,
    ICourseRepository courses,
    IEnrollmentRepository enrollments) : IEnrollmentService
{
    public async Task<List<EnrollmentResponseDto>> GetAllAsync()
    {
        var list = await enrollments.GetAllAsync();
        return list.Select(e => e.ToDto()).ToList();
    }

    public async Task<EnrollmentResponseDto> GetByIdAsync(int id)
    {
        var enrollment = await enrollments.GetByIdAsync(id)
            ?? throw new NotFoundException($"Enrollment {id} was not found.");
        return enrollment.ToDto();
    }

    public async Task<List<CourseResponseDto>> GetMyCoursesAsync(string studentEmail)
    {
        var list = await enrollments.GetByStudentEmailAsync(studentEmail);
        return list
            .Where(e => e.Course is not null && e.Status == EnrollmentStatus.Paid)
            .Select(e => e.Course!.ToDto())
            .ToList();
    }

    public async Task<EnrollmentResponseDto> EnrollAsync(int studentId, int courseId)
    {
        var student = await students.GetByIdAsync(studentId)
            ?? throw new NotFoundException($"Student {studentId} was not found.");

        var course = await courses.GetByIdAsync(courseId)
            ?? throw new NotFoundException($"Course {courseId} was not found.");

        if (course.MaxStudents.HasValue)
        {
            var paidCount = await enrollments.CountPaidByCourseIdAsync(courseId);
            if (paidCount >= course.MaxStudents.Value)
                throw new ConflictException($"Course '{course.Title}' has reached its maximum capacity of {course.MaxStudents.Value} paid students.");
        }


        var enrollment = new Enrollment
        {
            StudentId = studentId,
            Student = student,
            CourseId = courseId,
            Course = course,
            EnrolledAt = DateTime.UtcNow,
            Status = course.Price == 0 ? EnrollmentStatus.Paid : EnrollmentStatus.Pending
        };

        await enrollments.CreateAsync(enrollment);
        return enrollment.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateEnrollmentDto dto)
    {
        var enrollment = await enrollments.GetByIdAsync(id)
            ?? throw new NotFoundException($"Enrollment {id} was not found.");

        if (enrollment.Status == EnrollmentStatus.Paid)
            throw new ConflictException("A Paid enrollment cannot be moved to another course.");

        var course = await courses.GetByIdAsync(dto.CourseId)
            ?? throw new NotFoundException($"Course {dto.CourseId} was not found.");

        enrollment.CourseId = dto.CourseId;
        enrollment.Course = course;
        await enrollments.UpdateAsync(enrollment);
    }

    public async Task DeleteAsync(int id)
    {
        var enrollment = await enrollments.GetByIdAsync(id)
            ?? throw new NotFoundException($"Enrollment {id} was not found.");

        if (enrollment.Status == EnrollmentStatus.Paid)
            throw new ConflictException("A Paid enrollment cannot be deleted.");

        await enrollments.DeleteAsync(enrollment);
    }


}
