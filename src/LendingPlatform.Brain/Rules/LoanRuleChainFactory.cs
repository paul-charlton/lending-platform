using LendingPlatform.Domain.Interfaces;

namespace LendingPlatform.Brain.Rules;

/// <summary>
/// Builds the composed decorator chain in one place, so callers (LoanManager,
/// Program.cs) depend only on ILoanRule and never need to know how the individual
/// rules are wired together. New rules can be added or reordered here without
/// touching anything downstream.
///
/// Order matters: GeneralLimitRule is outermost so it runs (and can short-circuit)
/// first, matching the spec's "General Limits" being checked before the
/// loan-size-specific rules.
/// </summary>
public static class LoanRuleChainFactory
{
    public static ILoanRule BuildDefaultChain()
    {
        ILoanRule chain = new ApprovedLoanRule();
        chain = new SubMillionRule(chain);
        chain = new MillionPlusRule(chain);
        chain = new GeneralLimitRule(chain);
        return chain;
    }
}
