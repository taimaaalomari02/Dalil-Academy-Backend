using Dalil_Academy.core.DTOs.Instructors;
using Dalil_Academy.core.Repository;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
namespace Dalil_Academy.Infra.Repository
{
    public class InstructorRepository(AppDbContext db): IInstructorRepository
    {
        public async Task<List<Instructor>> GetAllAsync()
        {
            return await db.Instructors.ToListAsync();

        }
        public async Task<Instructor?> GetByIdAsync(int id)
        {
            return await db.Instructors.FindAsync(id);

        }
        public async Task<Instructor> CreateAsync(Instructor instructor)
        {
            try
            {
                db.Instructors.Add(instructor);
                await db.SaveChangesAsync();

                return instructor;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation
                })
            {
                throw new ConflictException(
                    "An Instructor with this email already exists.");
            }
        }
        public async Task UpdateAsync(Instructor instructor)
        {
            try
            {
                db.Instructors.Update(instructor);
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation
                })
            {
                throw new ConflictException(
                    "Instructor with this email already exists.");
            }
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var instructor = await db.Instructors.FindAsync(id);

            if (instructor is null)
                return false;

            db.Instructors.Remove(instructor);
            await db.SaveChangesAsync();

            return true;
        }
    }
}
