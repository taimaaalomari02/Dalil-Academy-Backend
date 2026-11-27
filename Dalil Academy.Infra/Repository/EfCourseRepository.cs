using Dalil_Academy.core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcademy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Reflection.Metadata.Ecma335;

namespace DalilAcademy.Infra.Repository;

public class EfCourseRepository(AppDbContext db): ICourseRepository
{
    // Include Instructor =>lec6
    //public async Task<PageResult<CourseResponseDto>> GetPageAsync(int page, int pageSize)
    //{
    //    /*var courses= await db.Courses.ToListAsync();
    //    foreach (var c in courses)
    //        c.Instructor = await db.Instructors.FirstOrDefaultAsync(i => i.Id == c.InstructorId);
    //            return courses;=======>bad performance*/
    //   var count=await db.Courses.CountAsync();
    //    var items= await db.Courses.OrderBy(c => c.Id)
    //        .Skip((page - 1) * pageSize)//skip previous that we saw it 
    //        .Take(pageSize)
    //        .Select(c=>new CourseResponseDto(c.Id,c.Title,c.Price,c.Instructor.FullName)).ToListAsync();
    //    return new PageResult<CourseResponseDto>(items, page, pageSize, count);
    //}
    public async Task<PageResult<CourseResponseDto>> GetPageAsync(int page, int pageSize, decimal? minPrice, decimal? maxPrice)
    {
        var query = db.Courses.AsQueryable();

        if (minPrice.HasValue)
            query = query.Where(c => c.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(c => c.Price <= maxPrice.Value);

        var count = await query.CountAsync();
        var items = await query.OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CourseResponseDto(c.Id, c.Title, c.Price, c.Instructor.FullName, c.ImageUrl, c.MaxStudents))
            .ToListAsync();

        return new PageResult<CourseResponseDto>(items, page, pageSize, count);
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        return await db.Courses
            .Include(c => c.Instructor)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Course> CreateAsync(Course course)
    {
        try
        {
            db.Courses.Add(course);
            await db.SaveChangesAsync();

            // Load the instructor to show InstructorName
            await db.Entry(course).Reference(c => c.Instructor).LoadAsync();

            return course;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            throw new ConflictException(
                "A course with this title already exists.");
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.ForeignKeyViolation
            })
        {
            throw new NotFoundException(
                $"Instructor {course.InstructorId} was not found.");
        }
    }
    public async Task UpdateAsync(Course course)
    {
        try
        {
            db.Courses.Update(course);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            throw new ConflictException(
                "A course with this title already exists.");
        }
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var course = await db.Courses.FindAsync(id);

        if (course is null)
            return false;

        db.Courses.Remove(course);
        await db.SaveChangesAsync();

        return true;
    }
    //lab7 step 5
    public async Task<int> GetCountAsync()
    {
        return await db.Courses.CountAsync();
    }
    public async Task<List<StudentResponseDto>?> GetPaidStudentsAsync(int courseId)
    {
        if (!await db.Courses.AnyAsync(c => c.Id == courseId))
            return null;

        return await db.Enrollments
            .Where(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Paid)
            .Select(e => new StudentResponseDto(e.Student!.Id, e.Student.FullName, e.Student.Email))
            .ToListAsync();
    }


}
