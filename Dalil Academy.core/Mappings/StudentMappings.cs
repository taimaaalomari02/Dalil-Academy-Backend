using DalilAcademy.Core.Entities;
using global::DalilAcademy.Core.DTOs.Students;

namespace DalilAcademy.Core.Mappings
{
    public static class StudentMappings
    {
        // Convert Student Entity to StudentResponseDto
        public static StudentResponseDto ToDto(this Student student)
        {
            return new StudentResponseDto(
                student.Id,
                student.FullName,
                student.Email
            );
        }

        // Convert CreateStudentDto to Student Entity
        public static Student ToEntity(this CreateStudentDto dto)
        {
            return new Student
            {
                FullName = dto.FullName,
                Email = dto.Email
            };
        }

        // Update an existing Student Entity from UpdateStudentDto
        public static void UpdateFromDto(
            this Student student,
            UpdateStudentDto dto)
        {
            student.FullName = dto.FullName;
            student.Email = dto.Email;
        }
    }

}
