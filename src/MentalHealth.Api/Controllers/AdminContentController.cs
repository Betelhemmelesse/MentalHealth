using MediatR;
using MentalHealth.Application.Features.ContentAndAffirmations.Commands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/admin/content")]
[ApiController]
[Authorize(Roles = "Admin")]
public sealed class AdminContentController(ISender sender) : ControllerBase
{
    [HttpPost("affirmations")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> AddAffirmation(AddDailyAffirmationCommand command,
        CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return Ok(id);
    }

    [HttpPost("audio-items")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> AddAudioItem(AddContentItemCommand command,
        CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return Ok(id);
    }
}
