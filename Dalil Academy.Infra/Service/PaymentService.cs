using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using Microsoft.Extensions.Options;

namespace DalilAcademy.Infra.Service;

public class PaymentService(
    IEnrollmentRepository enrollments,
    IPaymentRepository payments,
    IPaymentGateway gateway,
    IOptions<PaypalSettings> options) : IPaymentService
{
    private readonly PaypalSettings _settings = options.Value;

    public async Task<PayResponseDto> PayAsync(int enrollmentId)
    {
        var enrollment = await enrollments.GetByIdAsync(enrollmentId)
            ?? throw new NotFoundException($"Enrollment {enrollmentId} was not found.");

        if (enrollment.Status == EnrollmentStatus.Paid)
            throw new ConflictException("This enrollment is already paid.");

        var amountUsd = Math.Round(enrollment.Course!.Price * _settings.JodToUsdRate, 2);

        PayPalOrderResult orderResult;
        try
        {
            orderResult = await gateway.CreateOrderAsync(amountUsd);
        }
        catch (HttpRequestException ex)
        {
            throw new ServiceUnavailableException($"PayPal error: {ex.Message}");
        }


        var payment = new Payment
        {
            EnrollmentId = enrollment.Id,
            Amount = amountUsd,
            Currency = "USD",
            PayPalOrderId = orderResult.OrderId,
            Status = PaymentStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        var saved = await payments.CreateAsync(payment);

        return new PayResponseDto(
            saved.Id,
            saved.PayPalOrderId,
            saved.Amount,
            saved.Currency,
            orderResult.ApprovalUrl);
    }

    public async Task<EnrollmentResponseDto> CaptureAsync(int enrollmentId)
    {
        var enrollment = await enrollments.GetByIdAsync(enrollmentId)
            ?? throw new NotFoundException($"Enrollment {enrollmentId} was not found.");

        if (enrollment.Status == EnrollmentStatus.Paid)
            throw new ConflictException("This enrollment is already paid.");

        var payment = await payments.GetLatestCreatedByEnrollmentIdAsync(enrollmentId)
            ?? throw new PaymentFailedException("Call /pay first.");

        bool isCompleted;
        try
        {
            isCompleted = await gateway.CaptureOrderAsync(payment.PayPalOrderId);
        }
        catch (HttpRequestException)
        {
            throw new ServiceUnavailableException("PayPal is currently unavailable. Please try again later.");
        }

        if (!isCompleted)
        {
            payment.Status = PaymentStatus.Failed;
            await payments.UpdateAsync(payment);
            throw new PaymentFailedException("Payment capture failed or was not approved yet.");
        }

        payment.Status = PaymentStatus.Completed;
        payment.PaidAt = DateTime.UtcNow;
        await payments.UpdateAsync(payment);

        enrollment.Status = EnrollmentStatus.Paid;
        await enrollments.UpdateAsync(enrollment);

        return enrollment.ToDto();
    }
}
