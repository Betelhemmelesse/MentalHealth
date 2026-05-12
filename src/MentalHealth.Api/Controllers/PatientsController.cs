using MediatR;
using MentalHealth.Application.Features.Patients.Commands;
using MentalHealth.Application.Features.Patients.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/patients")]
[ApiController]
[Authorize(Roles = "Patient")]
public sealed class PatientsController(ISender sender) : ControllerBase
{
    [HttpPost("wallet/fund")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> FundWallet(FundWalletCommand command, CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(PatientProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PatientProfileDto>> GetMe(CancellationToken cancellationToken)
    {
        var dto = await sender.Send(new GetPatientProfileQuery(), cancellationToken);
        return Ok(dto);
    }
}
