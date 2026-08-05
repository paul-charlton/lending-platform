using LendingPlatform.Domain.Entities;
using LendingPlatform.Domain.Interfaces;

namespace LendingPlatform.Brain.Rules;

/// <summary>
/// The decorator pattern's "concrete component" - the innermost link in the chain.
/// On its own it approves every application; all real policy is layered on top of it
/// by the decorators that wrap it (GeneralLimitRule, MillionPlusRule, SubMillionRule).
/// </summary>
public sealed class ApprovedLoanRule : ILoanRule
{
    public LoanDecision EvaluateLoan(Application request) =>
        LoanDecision.Approve("Application meets all lending criteria.");
}
