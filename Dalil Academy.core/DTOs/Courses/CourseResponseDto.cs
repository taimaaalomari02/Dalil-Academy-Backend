namespace DalilAcademy.Core.DTOs.Courses
{
    public record CourseResponseDto(
      int Id,
      string Title,
      decimal Price,
      string? InstructorName,
      string? ImageUrl,
      int? MaxStudents);

}