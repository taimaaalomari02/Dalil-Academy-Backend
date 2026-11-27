using Dalil_Academy.core.DTOs.Instructors;
using Dalil_Academy.core.Mappings;
using Dalil_Academy.core.Repository;
using Dalil_Academy.core.Service;
using Dalil_Academy.Infra.Repository;
using DalilAcademy.Core.Exceptions;

using FluentValidation;
namespace Dalil_Academy.Infra.Service
{
    public class InstructorService(IInstructorRepository instructorRepository,IValidator<CreateInstructorDto> createValidator,
    IValidator<UpdateInstructorDto> updateValidator) : IInstructorService
    {
       public async Task<List<InstructorResponseDto>> GetAllAsync()
        {
            var instructors = await instructorRepository.GetAllAsync();
            return instructors.Select(i => i.ToDto()).ToList();
        }
       public async Task<InstructorResponseDto> GetByIdAsync(int id)
        {
            var instructor = await instructorRepository.GetByIdAsync(id)
                             ?? throw new NotFoundException("Instructor not found");//for 404 error 
            return instructor.ToDto();
        }

        public async Task<InstructorResponseDto> CreateAsync(CreateInstructorDto dto){
            await createValidator.ValidateAndThrowAsync(dto);
            var instructor = dto.ToEntity();
            var created = await instructorRepository.CreateAsync(instructor);
            return created.ToDto();
        }
        public async Task UpdateAsync(int id, UpdateInstructorDto dto)
        {
            await updateValidator.ValidateAndThrowAsync(dto);  //for  400
            var instructor = await instructorRepository.GetByIdAsync(id)
                            ?? throw new NotFoundException("Instructor not found");//for 404 error 
            instructor.UpdateFromDto(dto);
            await instructorRepository.UpdateAsync(instructor);
           
        }
        public async Task DeleteAsync(int id)
        {
            if (!await instructorRepository.DeleteAsync(id))
                throw new NotFoundException($"Instructor {id} was not found.");     //  404
        }
    }
}
