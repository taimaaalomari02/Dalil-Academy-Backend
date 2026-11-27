using DalilAcademy.Core.DTOs.Enrollments;

namespace DalilAcademy.Core.Service;

public interface IPaymentService
{
    Task<PayResponseDto> PayAsync(int enrollmentId);
    Task<EnrollmentResponseDto> CaptureAsync(int enrollmentId);
}
