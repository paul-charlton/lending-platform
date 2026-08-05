namespace LendingPlatform.Domain.Entities;

/// <summary>
/// The outcome of evaluating an <see cref="Application"/> against the lending rules.
/// Immutable by design - a decision, once made, is a historical fact.
/// </summary>
public sealed class LoanDecision
{
    public bool IsApproved { get; }
    public string Reason { get; }

    private LoanDecision(bool isApproved, string reason)
    {
        IsApproved = isApproved;
        Reason = reason;
    }

    public static LoanDecision Approve(string reason) => new(true, reason);

    public static LoanDecision Decline(string reason) => new(false, reason);

    public override string ToString() => $"{(IsApproved ? "APPROVED" : "DECLINED")} - {Reason}";
}
