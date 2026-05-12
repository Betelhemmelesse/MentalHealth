using MentalHealth.Domain.Common;

namespace MentalHealth.Domain.Entities;

public sealed class Review : Entity
{
#pragma warning disable CS8618
    private Review()
    {
    }
#pragma warning restore CS8618

    private Review(Guid id, Guid professionalId, Guid patientId, int score, string? comment)
        : base(id)
    {
        if (score is < 1 or > 5)
            throw new DomainException("Review scores must fall between 1 and 5.");

        ProfessionalId = professionalId;
        PatientId = patientId;
        Score = score;
        Comment = comment;
    }

    public Guid ProfessionalId { get; private set; }

    public Guid PatientId { get; private set; }

    public int Score { get; private set; }

    public string? Comment { get; private set; }

    internal static Review Create(Guid professionalId, Guid patientId, int score, string? comment) =>
        new(Guid.NewGuid(), professionalId, patientId, score, comment);
}
