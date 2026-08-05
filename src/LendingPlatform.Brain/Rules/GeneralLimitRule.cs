using LendingPlatform.Domain.Entities;
using LendingPlatform.Domain.Interfaces;

namespace LendingPlatform.Brain.Rules;

/// <summary>
/// Declines any application outside the platform's overall lending limits.
/// Intended to sit as the outermost decorator so it runs before, and can
/// short-circuit, everything else in the chain.
/// </summary>
public sealed class GeneralLimitRule : LoanRuleDecorator
{
    private const decimal _minLoanAmount = 100_000m;
    private const decimal _maxLoanAmount = 1_500_000m;

    public GeneralLimitRule(ILoanRule inner) : base(inner)
    {
    }

    public override LoanDecision EvaluateLoan(Application request)
    {
        if (request.LoanAmount < _minLoanAmount || request.LoanAmount > _maxLoanAmount)
        {
            return LoanDecision.Decline(
                $"Loan amount must be between £{_minLoanAmount:N0} and £{_maxLoanAmount:N0}.");
        }

        return Inner.EvaluateLoan(request);
    }
}
