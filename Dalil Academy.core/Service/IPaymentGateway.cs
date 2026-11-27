namespace DalilAcademy.Core.Service;

public record PayPalOrderResult(string OrderId, string ApprovalUrl);

public interface IPaymentGateway
{
    Task<PayPalOrderResult> CreateOrderAsync(decimal amountUsd);
    Task<bool> CaptureOrderAsync(string orderId);
}
