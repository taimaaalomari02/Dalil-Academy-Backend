using Dalil_Academy.core.Entities;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.Service;
using DalilAcademy.Infra.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DalilAcademy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnrollmentsController(IEnrollmentService enrollmentService, IPaymentService paymentService) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<List<EnrollmentResponseDto>>> GetAll()
        => Ok(await enrollmentService.GetAllAsync());

    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<EnrollmentResponseDto>> GetById(int id)
        => Ok(await enrollmentService.GetByIdAsync(id));

    // Endpoint for students to get their own courses
    [HttpGet("me")]
    [Authorize(Roles = Roles.Student)]
    public async Task<ActionResult<List<CourseResponseDto>>> GetMyCourses()
    {
        var email = User.FindFirstValue(ClaimTypes.Email)!;
        return Ok(await enrollmentService.GetMyCoursesAsync(email));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<EnrollmentResponseDto>> Enroll(CreateEnrollmentDto dto)
    {
        var enrollment = await enrollmentService.EnrollAsync(dto.StudentId, dto.CourseId);
        return CreatedAtAction(nameof(GetById), new { id = enrollment.Id }, enrollment);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, UpdateEnrollmentDto dto)
    {
        await enrollmentService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await enrollmentService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id:int}/pay")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<PayResponseDto>> Pay(int id)
    => Ok(await paymentService.PayAsync(id));

    [HttpPost("{id:int}/capture")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<EnrollmentResponseDto>> Capture(int id)
        => Ok(await paymentService.CaptureAsync(id));

}
