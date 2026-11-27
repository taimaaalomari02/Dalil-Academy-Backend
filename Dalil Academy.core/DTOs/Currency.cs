using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.core.DTOs
{
  public record ConvertPriceRequestDto(decimal Amount, string FromCurrency, string ToCurrency);
  public record ConvertPriceResponseDto(decimal OriginalAmount, string FromCurrency,
      decimal ConvertedAmount,string ToCurrency,decimal ExchangeRate);

}
