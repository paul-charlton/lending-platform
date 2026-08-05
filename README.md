# Blackfinch Lending Platform - Technical Test

A console application simulating a basic lending platform.

## Running it

```bash
# Run the console app
dotnet run --project src/LendingPlatform.ConsoleApp/LendingPlatform.ConsoleApp.csproj

# Run the unit tests
dotnet test tests/LendingPlatform.Tests/LendingPlatform.Tests.csproj
```

## Architecture

The solution is split into four projects, each with a single direction of
dependency (Clean Architecture / dependency rule - outer layers depend on
inner ones, never the reverse):

``` .
LendingPlatform.Domain          <- entities & interfaces, no dependencies
    ^
LendingPlatform.Brain     <- use cases (LoanManager) and business rules
LendingPlatform.Infrastructure  <- LoanReporter (presentation-only concern)
    ^
LendingPlatform.ConsoleApp      <- composition root, console I/O
```

- **Domain**: `Applicant`, `Application`, `LoanDecision` entities and the
  `ILoanRule`, `ILoanManager`, `ILoanReporter` interfaces from the UML. No
  dependencies on anything else - this is the stable core.
- **Brain**: the loan rules (as decorators) and `LoanManager`, which
  implements `ILoanManager` and depends only on the `ILoanRule` /
  `ILoanReporter` abstractions (Dependency Inversion).
- **Infrastructure**: `LoanReporter`. Kept separate from Application because
  it's a pure presentation concern - swapping it for a CSV or file-based
  reporter wouldn't change any business rule.
- **ConsoleApp**: the composition root (`Program.cs`) that wires the concrete
  implementations together, plus a small `ConsoleInputProvider` that owns
  input validation/retry so `Program.cs` stays a thin orchestration loop.

### Decorator pattern for the loan rules

`ApprovedLoanRule` is the innermost "concrete component" - on its own it
approves everything. `GeneralLimitRule`, `MillionPlusRule` and `SubMillionRule`
are decorators (via the shared `LoanRuleDecorator` base) that each wrap an
inner `ILoanRule`:

- Each decorator runs its own check first.
- If it declines, it returns immediately (short-circuits the rest of the
  chain).
- Otherwise it delegates to the wrapped rule.

`MillionPlusRule` and `SubMillionRule` are self-guarding: each checks whether
it actually applies to the loan amount in front of it, and if not, passes
straight through to the next rule untouched. This means both can sit in the
same chain even though their conditions (`>= £1m` / `< £1m`) are mutually
exclusive.

`LoanRuleChainFactory` composes the chain in one place:

Adding a new rule (say, an affordability check) means writing one new
`LoanRuleDecorator` subclass and adding one line to the factory - nothing
else in the system needs to change (Open/Closed Principle).

Decorator pattern allows extensibility in the future without modifying
existing rules. These could be generated at runtime via configuration
and/or data.

## Assumptions

- **One applicant per submission**: the spec's console flow only asks for
  loan amount, asset value and credit score - no applicant identity - so
  each loop iteration creates a fresh `Applicant` that owns the one
  `Application` it submits. `Applicant` still exists as its own aggregate
  root per the UML composition, ready to hold multiple applications if
  applicant identity were added later.
- **"Total value of loans written to date"**: interpreted as the sum of
  *approved* loan amounts only (a declined application hasn't had a loan
  "written").
- **"Mean average LTV across all applications"**: taken literally - it's
  averaged across all applications processed, approved and declined alike.

## What I'd do differently for production

- Persist applications (EF Core / a repository behind an interface in
  Domain) rather than holding them in memory for the process lifetime.
- Externalise the rule thresholds (£100k/£1.5m, LTV bands, credit score
  bars) into configuration rather than constants, so policy changes don't
  need a redeploy.
- Add structured logging and a proper error-handling/retry strategy around
  user input rather than console `Console.Write`/`Console.ReadLine`.
- Use a DI container (`Microsoft.Extensions.DependencyInjection`) once the
  object graph grows beyond what a manual composition root comfortably
  handles.
- More thorough test coverage, including `LoanManager` and `LoanReporter`
  behaviour, edge cases around zero/negative asset values, and property-based
  tests over the LTV bands.
- Consider currency/culture handling explicitly (amounts are GBP; formatting
  currently relies on the running culture rather than being pinned to
  `en-GB`).
- Real applicant identity and authentication.
- Potential to be configured as an event sourced system

## AI log

Built with AI assistance. Used a single prompt as follows:

> i've attached a specification and domain uml design.
> Create a console application in c#, use the uml file to generate the domain model.
> Keep in mind DDD, clean architecture and SOLID principles.
> The loan rules should use the decorator pattern.
>
> The program.cs should create an instance of the LoanManager on startup. When running it accepts input from the user, prompting for the Loan amount, asset value and credit score.  Validate these inputs to make sure they are valid, outputting warnings if not and await a valid input.
> After the loan decision has been made, call the generate report and output the results.  Then allow the user to repeat the process.

AIs own writeup about what it did:

- Domain model (`Applicant`, `Application`, `LoanDecision`, and the three
  interfaces) was generated directly from the attached `domain.plantuml`
  file, including its multiplicities (Applicant owns Applications;
  LoanManager aggregates them; LoanManager composes the rule chain).
- The rule chain was deliberately designed so `MillionPlusRule` and
  `SubMillionRule` self-guard on applicability, so both can coexist in a
  single linear decorator chain despite their conditions being mutually
  exclusive - this was a specific design decision worth calling out if
  asked about it.
- The `ILoanReporter` signature was intentionally changed from the UML
  (parameterless) to take the application collection explicitly; flagged
  above rather than silently diverging.
