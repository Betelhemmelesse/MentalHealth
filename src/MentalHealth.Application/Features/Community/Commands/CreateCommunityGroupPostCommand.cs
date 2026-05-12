using MediatR;

namespace MentalHealth.Application.Features.Community.Commands;

public sealed record CreateCommunityGroupPostCommand(Guid CommunityGroupId, string Content) : IRequest<Guid>;
