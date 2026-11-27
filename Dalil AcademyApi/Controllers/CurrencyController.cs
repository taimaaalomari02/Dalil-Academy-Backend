using Dalil_Academy.core.DTOs;
using Dalil_Academy.core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Dalil_AcademyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController(ICurrencyService currencyervices) : ControllerBase
    {
        [HttpPost("convert")]
        public async Task<ActionResult<ConvertPriceResponseDto>> Convert(ConvertPriceRequestDto request)
        {
            return Ok(await currencyervices.ConvertAsync(request));
        }
    }
}
