using MediatR;
using MentalHealth.Application.Features.ContentAndAffirmations.Queries;
using MentalHealth.Application.Features.MoodAndTracking.Commands;
using MentalHealth.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/moods")]
[ApiController]
[Authorize]
public sealed class MoodsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Patient")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> LogMood(LogMoodCommand command, CancellationToken cancellationToken)
    {
        var moodLogId = await sender.Send(command, cancellationToken);
        return Ok(moodLogId);
    }

    [HttpGet("affirmation/{moodType}")]
    [ProducesResponseType(typeof(RandomAffirmationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RandomAffirmationDto>> GetRandomAffirmation(MoodType moodType,
        CancellationToken cancellationToken)
    {
        var item = await sender.Send(new GetRandomAffirmationByMoodQuery(moodType), cancellationToken);
        if (item is null)
            return NotFound();

        return Ok(item);
    }
}
