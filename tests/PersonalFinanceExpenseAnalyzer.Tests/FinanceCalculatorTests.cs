using PersonalFinanceExpenseAnalyzer.Services;

namespace PersonalFinanceExpenseAnalyzer.Tests;

public class FinanceCalculatorTests
{
    [Theory]
    [InlineData(1200.50, 200.25, 1000.25)]
    [InlineData(100, 150, -50)]
    public void Balance_subtracts_expenses_from_income(decimal income, decimal expenses, decimal expected)
        => Assert.Equal(expected, FinanceCalculator.Balance(income, expenses));

    [Theory]
    [InlineData(1000, 250, 75)]
    [InlineData(0, 0, 0)]
    [InlineData(100, 150, -50)]
    public void SavingsRate_handles_normal_zero_and_negative_savings(decimal income, decimal expenses, decimal expected)
        => Assert.Equal(expected, FinanceCalculator.SavingsRate(income, expenses));

    [Theory]
    [InlineData(3500, 5000, 70)]
    [InlineData(6000, 5000, 120)]
    [InlineData(300, 0, 0)]
    public void BudgetUsage_returns_percentage(decimal spent, decimal limit, decimal expected)
        => Assert.Equal(expected, FinanceCalculator.BudgetUsage(spent, limit));
}
