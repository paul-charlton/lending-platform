using LendingPlatform.Domain.Entities;
using LendingPlatform.Domain.Interfaces;

namespace LendingPlatform.Brain.Rules;

/// <summary>
/// Tiered LTV / credit score requirements for loans under £1 million.
/// Applications of £1 million or more are unaffected and simply pass through to the
/// next rule in the chain.
/// </summary>
public sealed class SubMillionRule : LoanRuleDecorator
{
    private const decimal _threshold = 1_000_000m;

    public SubMillionRule(ILoanRule inner) : base(inner)
    {
    }

    public override LoanDecision EvaluateLoan(Application request)
    {
        if (request.LoanAmount < _threshold)
        {
            var ltv = request.LoanToValue;

            if (ltv >= 90m)
                return LoanDecision.Decline("LTV of 90% or more is not accepted for loans under £1 million.");

            var (band, minCreditScore) = ltv switch
            {
                < 60m => ("under 60%", 750),
                < 80m => ("under 80%", 800),
                _ => ("under 90%", 900) // ltv is already known to be < 90 at this point
            };

            if (request.CreditScore < minCreditScore)
            {
                return LoanDecision.Decline(
                    $"For an LTV {band}, credit score must be at least {minCreditScore}.");
            }
        }

        return Inner.EvaluateLoan(request);
    }
}
