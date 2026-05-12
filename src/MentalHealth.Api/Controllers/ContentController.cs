using MediatR;
using MentalHealth.Application.Features.ContentAndAffirmations.Queries;
using MentalHealth.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/content")]
[ApiController]
[Authorize]
public sealed class ContentController(ISender sender) : ControllerBase
{
    [HttpGet("audios")]
    [ProducesResponseType(typeof(IReadOnlyList<AudioContentListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AudioContentListDto>>> GetAudiosByCategory(
        [FromQuery] AudioCategory category,
        CancellationToken cancellationToken)
    {
        var items = await sender.Send(new GetAudiosByCategoryQuery(category), cancellationToken);
        return Ok(items);
    }
}
