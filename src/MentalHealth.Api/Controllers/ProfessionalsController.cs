using MediatR;
using MentalHealth.Application.Features.UsersAndProfiles.Queries;
using MentalHealth.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Controllers;

[Route("api/professionals")]
[ApiController]
[Authorize]
public sealed class ProfessionalsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProfessionalLookupDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProfessionalLookupDto>>> GetByType([FromQuery] ProfessionalType type,
        CancellationToken cancellationToken)
    {
        var items = await sender.Send(new GetProfessionalsByTypeQuery(type), cancellationToken);
        return Ok(items);
    }
}
