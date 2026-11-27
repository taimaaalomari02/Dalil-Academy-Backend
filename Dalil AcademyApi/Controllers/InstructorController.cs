using Dalil_Academy.core.DTOs.Instructors;
using Dalil_Academy.core.Entities;
using Dalil_Academy.core.Service;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DalilAcademy.API.Controllers;

// Lab 6: zero try/catch blocks — errors go to GlobalExceptionHandler
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Admin)]
public class InstructorController(IInstructorService instructorService)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<InstructorResponseDto>>> GetAll()
        => Ok(await instructorService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InstructorResponseDto>> GetById(int id)
        => Ok(await instructorService.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<InstructorResponseDto>> Create(CreateInstructorDto dto)
    {
        var created = await instructorService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateInstructorDto  dto)
    {
        await instructorService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await instructorService.DeleteAsync(id);
        return NoContent();
    }
}
