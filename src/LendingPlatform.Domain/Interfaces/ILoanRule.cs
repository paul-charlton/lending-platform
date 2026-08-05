using LendingPlatform.Domain.Entities;

namespace LendingPlatform.Domain.Interfaces;

/// <summary>
/// A single, composable piece of lending policy. Concrete implementations are
/// combined using the decorator pattern (see LendingPlatform.Brain.Rules)
/// so new rules can be added, removed or reordered without modifying existing ones
/// (Open/Closed Principle).
/// </summary>
public interface ILoanRule
{
    LoanDecision EvaluateLoan(Application request);
}
