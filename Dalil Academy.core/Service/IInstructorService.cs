using Dalil_Academy.core.DTOs.Instructors;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.core.Service
{
    public interface IInstructorService
    {
        Task<List<InstructorResponseDto>> GetAllAsync();
        Task<InstructorResponseDto> GetByIdAsync(int id);
        Task<InstructorResponseDto> CreateAsync(CreateInstructorDto dto);
        Task UpdateAsync(int id, UpdateInstructorDto dto);
        Task DeleteAsync(int id);
    }
}
