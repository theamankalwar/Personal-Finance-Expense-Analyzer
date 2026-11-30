namespace PersonalFinanceExpenseAnalyzer.Services;
public static class FinanceCalculator
{
    public static decimal Balance(decimal income, decimal expenses) => Math.Round(income - expenses, 2, MidpointRounding.AwayFromZero);
    public static decimal SavingsRate(decimal income, decimal expenses) => income <= 0 ? 0 : Math.Round(Balance(income, expenses) / income * 100, 2);
    public static decimal BudgetUsage(decimal spent, decimal limit) => limit <= 0 ? 0 : Math.Round(spent / limit * 100, 2);
}
