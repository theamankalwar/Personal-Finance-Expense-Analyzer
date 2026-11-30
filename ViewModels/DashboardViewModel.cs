using PersonalFinanceExpenseAnalyzer.Models;
namespace PersonalFinanceExpenseAnalyzer.ViewModels;
public class DashboardViewModel
{
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal Income { get; set; }
    public decimal Expenses { get; set; }
    public decimal Balance { get; set; }
    public decimal Savings => Income - Expenses;
    public List<FinanceTransaction> Recent { get; set; } = [];
    public List<CategorySpend> Categories { get; set; } = [];
    public List<MonthlyTrend> Trends { get; set; } = [];
    public List<BudgetRowViewModel> Budgets { get; set; } = [];
}
public class CategorySpend { public string Label { get; set; } = ""; public decimal Amount { get; set; } }
public class MonthlyTrend { public string Label { get; set; } = ""; public decimal Income { get; set; } public decimal Expenses { get; set; } }
public class BudgetRowViewModel
{
    public int Id { get; set; }
    public string Label { get; set; } = "";
    public decimal Limit { get; set; }
    public decimal Spent { get; set; }
    public decimal Percent => Limit == 0 ? 0 : Math.Min(100, Spent / Limit * 100);
}
