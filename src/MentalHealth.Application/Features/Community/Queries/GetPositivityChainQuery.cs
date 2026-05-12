using MediatR;

namespace MentalHealth.Application.Features.Community.Queries;

public sealed record GetPositivityChainQuery : IRequest<IReadOnlyList<PositivityChainItemDto>>;

public sealed class PositivityChainItemDto
{
    public Guid Id { get; set; }
    public Guid CreatorPatientId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }
}
