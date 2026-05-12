using MediatR;

namespace MentalHealth.Application.Features.Patients.Queries;

public sealed record GetPatientProfileQuery : IRequest<PatientProfileDto>;

public sealed class PatientProfileDto
{
    public Guid Id { get; set; }
    public Guid IdentityUserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public decimal WalletAmount { get; set; }
    public string WalletCurrency { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public bool OfflineModeEnabled { get; set; }
    public bool VoiceGuidanceEnabled { get; set; }
}
