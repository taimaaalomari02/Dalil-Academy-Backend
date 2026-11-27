using Dalil_Academy.core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.core.Service
{
    public interface ICurrencyService
    {
        Task<ConvertPriceResponseDto> ConvertAsync(ConvertPriceRequestDto request);
    }
}
