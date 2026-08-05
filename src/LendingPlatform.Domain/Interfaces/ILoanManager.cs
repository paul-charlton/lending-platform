using LendingPlatform.Domain.Entities;

namespace LendingPlatform.Domain.Interfaces;

/// <summary>
/// Application-facing use case boundary for the lending platform.
/// </summary>
public interface ILoanManager
{
    LoanDecision RequestLoan(Application request);

    string GenerateReport();
}
