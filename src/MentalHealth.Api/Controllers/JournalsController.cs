using MediatR;
using MentalHealth.Application.Features.ClinicalTools.Commands;
using MentalHealth.Application.Features.ClinicalTools.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/journals")]
[ApiController]
[Authorize(Roles = "Patient")]
public sealed class JournalsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<JournalEntryItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<JournalEntryItemDto>>> GetMine(CancellationToken cancellationToken)
    {
        var items = await sender.Send(new GetJournalEntriesQuery(), cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> Create(CreateJournalEntryCommand command,
        CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return Ok(id);
    }
}
