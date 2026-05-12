using MediatR;
using MentalHealth.Application.Features.BookingAndPayments.Commands;
using MentalHealth.Application.Features.BookingAndPayments.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/sessions")]
[ApiController]
[Authorize]
public sealed class SessionsController(ISender sender) : ControllerBase
{
    [HttpGet("mine")]
    [Authorize(Roles = "Patient")]
    [ProducesResponseType(typeof(IReadOnlyList<SessionListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SessionListItemDto>>> GetMySessions(CancellationToken cancellationToken)
    {
        var items = await sender.Send(new GetMySessionsQuery(), cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    [Authorize(Roles = "Patient")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> BookSession(BookSessionCommand command, CancellationToken cancellationToken)
    {
        var sessionId = await sender.Send(command, cancellationToken);
        return Ok(sessionId);
    }

    [HttpPost("{sessionId:guid}/confirm")]
    [Authorize(Roles = "Professional,Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ConfirmSession(Guid sessionId, CancellationToken cancellationToken)
    {
        await sender.Send(new ConfirmSessionCommand(sessionId), cancellationToken);
        return NoContent();
    }

    [HttpPost("{sessionId:guid}/cancel")]
    [Authorize(Roles = "Patient,Professional,Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CancelSession(Guid sessionId, [FromBody] CancelSessionBody body,
        CancellationToken cancellationToken)
    {
        await sender.Send(new CancelSessionCommand(sessionId, body.Reason), cancellationToken);
        return NoContent();
    }

    [HttpPost("{sessionId:guid}/complete")]
    [Authorize(Roles = "Professional,Admin")]
    [ProducesResponseType(typeof(CompleteSessionResult), StatusCodes.Status200OK)]
    public async Task<ActionResult<CompleteSessionResult>> CompleteSession(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var outcome = await sender.Send(new CompleteSessionCommand(sessionId), cancellationToken);
        return Ok(outcome);
    }
}

public sealed record CancelSessionBody(string? Reason);
