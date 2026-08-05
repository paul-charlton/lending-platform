using LendingPlatform.Domain.Entities;
using LendingPlatform.Domain.Interfaces;

namespace LendingPlatform.Brain.Rules;

/// <summary>
/// Stricter LTV and credit score requirements for loans of £1 million or more.
/// Applications under £1 million are unaffected and simply pass through to the
/// next rule in the chain.
/// </summary>
public sealed class MillionPlusRule : LoanRuleDecorator
{
    private const decimal _threshold = 1_000_000m;
    private const decimal _maxLtv = 60m;
    private const int _minCreditScore = 950;

    public MillionPlusRule(ILoanRule inner) : base(inner)
    {
    }

    public override LoanDecision EvaluateLoan(Application request)
    {
        if (request.LoanAmount >= _threshold)
        {
            if (request.LoanToValue > _maxLtv)
            {
                return LoanDecision.Decline(
                    $"For loans of £1 million or more, LTV must be {_maxLtv}% or less.");
            }

            if (request.CreditScore < _minCreditScore)
            {
                return LoanDecision.Decline(
                    $"For loans of £1 million or more, credit score must be at least {_minCreditScore}.");
            }
        }

        return Inner.EvaluateLoan(request);
    }
}
