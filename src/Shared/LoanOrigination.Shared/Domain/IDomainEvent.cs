namespace LoanOrigination.Shared.Domain;

/// <summary>
/// A fact that already happened, named in the past tense: LoanApplicationSubmitted,
/// not SubmitLoanApplication. Implementations are records.
/// </summary>
public interface IDomainEvent
{
    Guid EventId { get; }

    DateTimeOffset OccurredOn { get; }
}
