namespace DalilAcademy.Core.DTOs.Enrollments;

public record PayResponseDto(
    int PaymentId,
    string OrderId,
    decimal Amount,
    string Currency,
    string ApprovalUrl);

