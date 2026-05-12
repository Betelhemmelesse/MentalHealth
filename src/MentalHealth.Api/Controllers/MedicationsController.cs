using MediatR;
using MentalHealth.Application.Features.ClinicalTools.Commands;
using MentalHealth.Application.Features.ClinicalTools.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/medications")]
[ApiController]
[Authorize(Roles = "Patient")]
public sealed class MedicationsController(ISender sender) : ControllerBase
{
    [HttpGet("plans")]
    [ProducesResponseType(typeof(IReadOnlyList<MedicationPlanItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MedicationPlanItemDto>>> GetPlans(CancellationToken cancellationToken)
    {
        var items = await sender.Send(new GetMedicationPlansQuery(), cancellationToken);
        return Ok(items);
    }

    [HttpPost("plans")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> AddPlan(AddMedicationPlanCommand command,
        CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return Ok(id);
    }

    [HttpPost("plans/{planId:guid}/adherence")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> LogAdherence(
        Guid planId,
        LogMedicationAdherenceCommand body,
        CancellationToken cancellationToken)
    {
        var id = await sender.Send(body with { MedicationPlanId = planId }, cancellationToken);
        return Ok(id);
    }
}
