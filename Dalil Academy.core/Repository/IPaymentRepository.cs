using DalilAcademy.Core.Entities;

namespace DalilAcademy.Core.Repository;

public interface IPaymentRepository
{
    Task<Payment> CreateAsync(Payment payment);
    Task<Payment?> GetLatestCreatedByEnrollmentIdAsync(int enrollmentId);
    Task UpdateAsync(Payment payment);
}
