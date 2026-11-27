using System;
using System.Collections.Generic;
using System.Text;
using global::DalilAcademy.Core.Entities;

namespace DalilAcademy.Core.Repository
{

    public interface IEnrollmentRepository
    {
        Task<List<Enrollment>> GetAllAsync();
        Task<Enrollment?> GetByIdAsync(int id);
        Task<List<Enrollment>> GetByStudentEmailAsync(string email);
        Task<Enrollment> CreateAsync(Enrollment enrollment);
        Task UpdateAsync(Enrollment enrollment);
        Task DeleteAsync(Enrollment enrollment);
        Task<int> CountPaidByCourseIdAsync(int courseId);
    }

}
