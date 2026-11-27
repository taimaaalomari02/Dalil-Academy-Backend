namespace DalilAcademy.Infra.Service;

public class PaypalSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = string.Empty;
    public decimal JodToUsdRate { get; set; } = 1.41m;
}
