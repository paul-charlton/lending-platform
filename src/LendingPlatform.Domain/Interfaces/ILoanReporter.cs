using LendingPlatform.Domain.Entities;

namespace LendingPlatform.Domain.Interfaces;

/// <summary>
/// Produces a human-readable summary of processed applications.
///
/// Deviation from the UML: the diagram shows a parameterless GenerateReport(): String.
/// A working reporter needs the application data to report on, so rather than have
/// LoanReporter hold its own copy of state (a second source of truth alongside
/// LoanManager's list), the data is passed in by the caller at call time. This keeps
/// LoanReporter stateless and keeps LoanManager as the single owner of application
/// history. See README for further discussion.
/// </summary>
public interface ILoanReporter
{
    string GenerateReport(IReadOnlyCollection<Application> applications);
}
