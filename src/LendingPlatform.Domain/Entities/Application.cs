namespace LendingPlatform.Domain.Entities;

/// <summary>
/// A single loan application. Created via <see cref="Applicant.SubmitApplication"/>
/// (or the <see cref="Create"/> factory) so that domain invariants are always enforced
/// - there is no public constructor that could leave one in an invalid state.
/// </summary>
public sealed class Application
{
    public Guid Id { get; }
    public decimal LoanAmount { get; }
    public decimal AssetValue { get; }
    public int CreditScore { get; }
    public LoanDecision? Decision { get; private set; }

    /// <summary>
    /// Derived attribute (UML: /LoanToValue) - the loan amount expressed as a
    /// percentage of the asset value it is secured against.
    /// </summary>
    public decimal LoanToValue => AssetValue == 0m
        ? 0m
        : Math.Round(LoanAmount / AssetValue * 100m, 2);

    private Application(decimal loanAmount, decimal assetValue, int creditScore)
    {
        Id = Guid.NewGuid();
        LoanAmount = loanAmount;
        AssetValue = assetValue;
        CreditScore = creditScore;
    }

    /// <summary>
    /// Factory method enforcing domain invariants at creation time. The console app
    /// also validates raw user input before this is called, but the domain never
    /// trusts its callers - this is defence in depth, not duplication.
    /// </summary>
    public static Application Create(decimal loanAmount, decimal assetValue, int creditScore)
    {
        if (loanAmount <= 0)
            throw new ArgumentOutOfRangeException(nameof(loanAmount), "Loan amount must be greater than zero.");

        if (assetValue <= 0)
            throw new ArgumentOutOfRangeException(nameof(assetValue), "Asset value must be greater than zero.");

        if (creditScore is < 1 or > 999)
            throw new ArgumentOutOfRangeException(nameof(creditScore), "Credit score must be between 1 and 999.");

        return new Application(loanAmount, assetValue, creditScore);
    }

    /// <summary>
    /// Attaches the outcome of rule evaluation. UML models this as a 0..1 relationship,
    /// so an application may be undecided but may never be decided twice.
    /// </summary>
    public void ApplyDecision(LoanDecision decision)
    {
        if (Decision is not null)
            throw new InvalidOperationException("A decision has already been recorded for this application.");

        Decision = decision ?? throw new ArgumentNullException(nameof(decision));
    }
}
