using MediatR;
using MentalHealth.Application.Features.Community.Commands;
using MentalHealth.Application.Features.Community.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/community")]
[ApiController]
[Authorize]
public sealed class CommunityController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PositivityChainItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PositivityChainItemDto>>> GetLatest(CancellationToken cancellationToken)
    {
        var items = await sender.Send(new GetPositivityChainQuery(), cancellationToken);
        return Ok(items);
    }

    [HttpPost("positivity-chains")]
    [Authorize(Roles = "Patient")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> AddPositivityMessage(AddPositivityChainMessageCommand command,
        CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return Ok(id);
    }

    [HttpPost("groups/{groupId:guid}/posts")]
    [Authorize(Roles = "Patient")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> CreateGroupPost(
        Guid groupId,
        [FromBody] CreateCommunityGroupPostBody body,
        CancellationToken cancellationToken)
    {
        var id = await sender.Send(new CreateCommunityGroupPostCommand(groupId, body.Content), cancellationToken);
        return Ok(id);
    }
}

public sealed record CreateCommunityGroupPostBody(string Content);
