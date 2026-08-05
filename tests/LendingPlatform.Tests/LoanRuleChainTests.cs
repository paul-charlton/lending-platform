using LendingPlatform.Brain.Rules;
using LendingPlatform.Domain.Entities;
using LendingPlatform.Domain.Interfaces;
using Xunit;

namespace LendingPlatform.Tests;

public class LoanRuleChainTests
{
    private readonly ILoanRule _rules = LoanRuleChainFactory.BuildDefaultChain();

    [Theory]
    [InlineData(99_999, 100_000)]   // below the minimum
    [InlineData(1_500_001, 2_000_000)] // above the maximum
    public void Declines_when_outside_general_limits(decimal loanAmount, decimal assetValue)
    {
        var application = Application.Create(loanAmount, assetValue, 999);

        var decision = _rules.EvaluateLoan(application);

        Assert.False(decision.IsApproved);
    }

    [Fact]
    public void Million_plus_loan_declines_when_ltv_exceeds_60_percent()
    {
        // £1.2m loan against £1.9m asset -> LTV ~63%
        var application = Application.Create(1_200_000m, 1_900_000m, 999);

        var decision = _rules.EvaluateLoan(application);

        Assert.False(decision.IsApproved);
    }

    [Fact]
    public void Million_plus_loan_approves_when_ltv_and_credit_score_meet_bar()
    {
        // £1.2m loan against £2.1m asset -> LTV ~57%
        var application = Application.Create(1_200_000m, 2_100_000m, 960);

        var decision = _rules.EvaluateLoan(application);

        Assert.True(decision.IsApproved);
    }

    [Fact]
    public void Sub_million_loan_declines_when_ltv_is_90_percent_or_more()
    {
        var application = Application.Create(900_000m, 1_000_000m, 999);

        var decision = _rules.EvaluateLoan(application);

        Assert.False(decision.IsApproved);
    }

    [Theory]
    [InlineData(500_000, 1_000_000, 749, false)] // LTV 50% (<60%), needs >=750
    [InlineData(500_000, 1_000_000, 750, true)]
    [InlineData(700_000, 1_000_000, 799, false)] // LTV 70% (<80%), needs >=800
    [InlineData(700_000, 1_000_000, 800, true)]
    [InlineData(850_000, 1_000_000, 899, false)] // LTV 85% (<90%), needs >=900
    [InlineData(850_000, 1_000_000, 900, true)]
    public void Sub_million_loan_applies_the_correct_ltv_tier(
        decimal loanAmount, decimal assetValue, int creditScore, bool expectedApproved)
    {
        var application = Application.Create(loanAmount, assetValue, creditScore);

        var decision = _rules.EvaluateLoan(application);

        Assert.Equal(expectedApproved, decision.IsApproved);
    }

    [Fact]
    public void Loan_to_value_is_calculated_as_a_percentage()
    {
        var application = Application.Create(500_000m, 1_000_000m, 800);

        Assert.Equal(50m, application.LoanToValue);
    }
}
