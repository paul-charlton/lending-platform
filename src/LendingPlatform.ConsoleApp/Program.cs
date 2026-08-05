using LendingPlatform.Brain.Rules;
using LendingPlatform.Brain.Services;
using LendingPlatform.ConsoleApp.Input;
using LendingPlatform.Domain.Entities;
using LendingPlatform.Domain.Interfaces;
using LendingPlatform.Infrastructure.Reporting;

// ---- Composition root -----------------------------------------------------
// Everything below is wired up against interfaces (DIP); nothing downstream of
// this block ever new()s a concrete rule or reporter.
ILoanRule loanRuleChain = LoanRuleChainFactory.BuildDefaultChain();
ILoanReporter reporter = new LoanReporter();
ILoanManager loanManager = new LoanManager(loanRuleChain, reporter);

Console.WriteLine("=== Blackfinch Lending Platform ===");
Console.WriteLine();

var keepGoing = true;
while (keepGoing)
{
    Console.WriteLine("--- New Loan Application ---");

    var loanAmount = ConsoleInputProvider.ReadPositiveDecimal("Loan amount (GBP): ");
    var assetValue = ConsoleInputProvider.ReadPositiveDecimal("Asset value (GBP): ");
    var creditScore = ConsoleInputProvider.ReadCreditScore("Applicant's credit score (1-999): ");

    // Each application in this simple console flow represents a new applicant,
    // since no applicant-identifying data is captured by the spec. The Applicant
    // aggregate root still owns the Application it creates (per the UML).
    var applicant = new Applicant();
    var application = applicant.SubmitApplication(loanAmount, assetValue, creditScore);

    var decision = loanManager.RequestLoan(application);

    Console.WriteLine();
    Console.WriteLine($"Decision: {(decision.IsApproved ? "SUCCESSFUL" : "DECLINED")}");
    Console.WriteLine($"Reason:   {decision.Reason}");
    Console.WriteLine($"LTV:      {application.LoanToValue:0.00}%");
    Console.WriteLine();

    Console.WriteLine(loanManager.GenerateReport());
    Console.WriteLine();

    keepGoing = ConsoleInputProvider.ReadYesNo("Process another application? (y/n): ");
    Console.WriteLine();
}

Console.WriteLine("Goodbye.");
