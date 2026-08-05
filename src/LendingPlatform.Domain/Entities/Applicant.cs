namespace LendingPlatform.Domain.Entities;

/// <summary>
/// Aggregate root that owns the applications submitted against it
/// (UML composition: Applicant "1" *-- "0..*" Application). Applications can only be
/// created through the applicant, so the aggregate root always controls its own
/// consistency boundary.
/// </summary>
public sealed class Applicant
{
    private readonly List<Application> _applications = new();

    public Guid Id { get; } = Guid.NewGuid();

    public IReadOnlyCollection<Application> Applications => _applications.AsReadOnly();

    public Application SubmitApplication(decimal loanAmount, decimal assetValue, int creditScore)
    {
        var application = Application.Create(loanAmount, assetValue, creditScore);
        _applications.Add(application);
        return application;
    }
}
