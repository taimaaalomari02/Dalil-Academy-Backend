namespace DalilAcademy.Core.DTOs.Enrollments;

public record EnrollmentResponseDto(
    int Id,
    int StudentId,
    string StudentName,
    int CourseId,
    string CourseTitle,
    DateTime EnrolledAt,
    string Status);
