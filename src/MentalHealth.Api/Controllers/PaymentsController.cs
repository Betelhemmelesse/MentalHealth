using MediatR;
using MentalHealth.Application.Features.BookingAndPayments.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/payments")]
[ApiController]
[Authorize(Roles = "Professional")]
public sealed class PaymentsController(ISender sender) : ControllerBase
{
    [HttpGet("earnings")]
    [ProducesResponseType(typeof(ProfessionalEarningsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProfessionalEarningsDto>> GetMyEarnings(CancellationToken cancellationToken)
    {
        var dto = await sender.Send(new GetProfessionalEarningsQuery(), cancellationToken);
        return Ok(dto);
    }
}
