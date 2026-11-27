using Dalil_Academy.core.DTOs.Instructors;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace Dalil_Academy.core.Mappings
{
    public static class InstructorMappings
    {
        // Convert Instructor Entity to InstructorResponseDto
        public static InstructorResponseDto ToDto(this Instructor instructor)
        {
            return new InstructorResponseDto(
                instructor.Id,
                instructor.FullName,
                instructor.Email
            );
        }
        // Convert CreateInstructorDto to Instructor Entity
        public static Instructor ToEntity(this CreateInstructorDto dto)
        {
            return new Instructor
            {
                FullName = dto.FullName,
                Email = dto.Email
            };
        }
        // Update an existing Instructor Entity from UpdateInstructorDto
        public static void UpdateFromDto(this Instructor instructor,UpdateInstructorDto dto)
        {
            instructor.FullName = dto.FullName;
            instructor.Email = dto.Email;
        }

    }
}
