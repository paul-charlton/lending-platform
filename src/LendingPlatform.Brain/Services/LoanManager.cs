using LendingPlatform.Domain.Entities;
using LendingPlatform.Domain.Interfaces;

namespace LendingPlatform.Brain.Services;

/// <summary>
/// Orchestrates loan decisioning and reporting. Depends only on abstractions
/// (ILoanRule, ILoanReporter) so the composed rule chain and reporter
/// implementation can be swapped without changing this class (DIP).
/// </summary>
public sealed class LoanManager : ILoanManager
{
    private readonly ILoanRule _loanRule;
    private readonly ILoanReporter _reporter;
    private readonly List<Application> _applications = new();

    public LoanManager(ILoanRule loanRule, ILoanReporter reporter)
    {
        _loanRule = loanRule ?? throw new ArgumentNullException(nameof(loanRule));
        _reporter = reporter ?? throw new ArgumentNullException(nameof(reporter));
    }

    public LoanDecision RequestLoan(Application request)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));

        var decision = _loanRule.EvaluateLoan(request);
        request.ApplyDecision(decision);
        _applications.Add(request);

        return decision;
    }

    public string GenerateReport() => _reporter.GenerateReport(_applications.AsReadOnly());
}
