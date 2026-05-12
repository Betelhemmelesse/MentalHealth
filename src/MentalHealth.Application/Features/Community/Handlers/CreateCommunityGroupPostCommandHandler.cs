using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.Community.Commands;
using MentalHealth.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.Community.Handlers;

public sealed class CreateCommunityGroupPostCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<CreateCommunityGroupPostCommand, Guid>
{
    public async Task<Guid> Handle(CreateCommunityGroupPostCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var patient = await db.Patients.SingleOrDefaultAsync(p => p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken)
            ?? throw new ResourceNotFoundException("Patient profile was not found for the current user.");

        var group = await db.CommunityGroups.SingleOrDefaultAsync(g => g.Id == request.CommunityGroupId,
            cancellationToken)
            ?? throw new ResourceNotFoundException($"Community group `{request.CommunityGroupId}` was not found.");

        var post = group.SharePost(patient.Id, request.Content);
        await db.SaveChangesAsync(cancellationToken);

        return post.Id;
    }
}
