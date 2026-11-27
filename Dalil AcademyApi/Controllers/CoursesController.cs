using Dalil_Academy.core.DTOs;
using Dalil_Academy.core.Entities;
using Dalil_Academy.core.Storage;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DalilAcademy.API.Controllers;

// Lecture 6: no try/catch, no null checks 
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CoursesController(ICourseService courseService, IImageService images)
    : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PageResult<CourseResponseDto>>> GetAll(
     [FromQuery] int page = 1,
     [FromQuery] int pageSize = 10,
     [FromQuery] decimal? minPrice = null,
     [FromQuery] decimal? maxPrice = null)
    {
        return Ok(await courseService.GetPageAsync(page, pageSize, minPrice, maxPrice));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]

    public async Task<ActionResult<CourseResponseDto>> GetById(int id)
        => Ok(await courseService.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles =Roles.Admin)]
    public async Task<ActionResult<CourseResponseDto>> Create(CreateCourseDto dto)
    {
        var created = await courseService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]

    public async Task<IActionResult> Update(int id, UpdateCourseDto dto)
    {
        await courseService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]

    public async Task<IActionResult> Delete(int id)
    {
        await courseService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("count")]//lab7 step5
    public async Task<ActionResult<int>> GetCount()
    => Ok(await courseService.GetCountAsync());

    //lecture 9: upload image
    [HttpPost("upload-image")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> UploadImage(IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        var url = await images.SaveCourseImageAsync(stream, file.FileName, file.Length);
        return Ok(new {imageUrl=url});
    }
    [HttpGet("{courseId:int}/students")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<List<StudentResponseDto>>> GetPaidStudents(int courseId)
    => Ok(await courseService.GetPaidStudentsAsync(courseId));


}
