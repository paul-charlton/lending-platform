using System.Text;
using LendingPlatform.Domain.Entities;
using LendingPlatform.Domain.Interfaces;

namespace LendingPlatform.Infrastructure.Reporting;

/// <summary>
/// Builds a plain-text summary of processed applications. Considered
/// "infrastructure" rather than a domain/application concern because it is purely
/// about presentation - swapping this for a CSV, HTML or file-based reporter
/// wouldn't change any business rule.
/// </summary>
public sealed class LoanReporter : ILoanReporter
{
    public string GenerateReport(IReadOnlyCollection<Application> applications)
    {
        var sb = new StringBuilder();
        sb.AppendLine("---- Loan Portfolio Report ----");

        if (applications.Count == 0)
        {
            sb.AppendLine("No applications have been processed yet.");
            return sb.ToString();
        }

        var approved = applications.Where(a => a.Decision is { IsApproved: true }).ToList();
        var declined = applications.Where(a => a.Decision is { IsApproved: false }).ToList();

        var totalValueWritten = approved.Sum(a => a.LoanAmount);
        var meanLtv = applications.Average(a => a.LoanToValue);

        sb.AppendLine($"Total applicants: {applications.Count} (Successful: {approved.Count}, Declined: {declined.Count})");
        sb.AppendLine($"Total value of loans written to date: £{totalValueWritten:N0}");
        sb.AppendLine($"Mean average LTV across all applications: {meanLtv:0.00}%");

        return sb.ToString();
    }
}
