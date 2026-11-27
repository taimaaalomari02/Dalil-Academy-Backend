using Dalil_Academy.core.DTOs;
using Dalil_Academy.core.Entities;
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
public class StudentsController(IStudentService studentService)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PageResult<StudentResponseDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    => Ok(await studentService.GetPageAsync(page, pageSize));


    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id)
        => Ok(await studentService.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> Create(CreateStudentDto dto)
    {
        var created = await studentService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateStudentDto dto)
    {
        await studentService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await studentService.DeleteAsync(id);
        return NoContent();
    }

    // L5 : all courses a student is enrolled in (Include + ThenInclude)
    [HttpGet("{id:int}/courses")]
    public async Task<ActionResult<StudentWithCoursesResponseDto>> GetCourses(int id)
    => Ok(await studentService.GetCoursesAsync(id));

}
