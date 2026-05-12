using MediatR;
using MentalHealth.Application.Features.Assessments.Commands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/assessments")]
[ApiController]
[Authorize(Roles = "Patient")]
public sealed class AssessmentsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> Submit(SubmitAssessmentCommand command, CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return Ok(id);
    }
}
