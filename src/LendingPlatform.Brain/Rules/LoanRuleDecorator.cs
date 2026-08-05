using LendingPlatform.Domain.Entities;
using LendingPlatform.Domain.Interfaces;

namespace LendingPlatform.Brain.Rules;

/// <summary>
/// Base decorator for the ILoanRule chain. Each concrete rule wraps an inner
/// ILoanRule; it performs its own check and, if it doesn't decline the application
/// outright, delegates to the wrapped rule for the rest of the chain. This lets
/// individual rules be added, removed or reordered independently (SRP + OCP) instead
/// of living inside one large conditional block.
/// </summary>
public abstract class LoanRuleDecorator : ILoanRule
{
    protected ILoanRule Inner { get; }

    protected LoanRuleDecorator(ILoanRule inner)
    {
        Inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public abstract LoanDecision EvaluateLoan(Application request);
}
