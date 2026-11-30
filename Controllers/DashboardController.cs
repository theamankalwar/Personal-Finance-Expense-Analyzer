using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceExpenseAnalyzer.Data;
using PersonalFinanceExpenseAnalyzer.Models;
using PersonalFinanceExpenseAnalyzer.ViewModels;

namespace PersonalFinanceExpenseAnalyzer.Controllers;

[Authorize]
public class DashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(int? month, int? year)
    {
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await DbInitializer.SeedCategoriesAsync(db, uid);
        var now = DateTime.Today;
        var m = month is >= 1 and <= 12 ? month.Value : now.Month;
        var y = year is >= 2000 and <= 9999 ? year.Value : now.Year;
        var start = new DateTime(y, m, 1); var end = start.AddMonths(1);
        var records = db.Transactions.Where(t => t.UserId == uid);
        var current = await records.Where(t => t.Date >= start && t.Date < end).ToListAsync();
        var vm = new DashboardViewModel {
            Month=m, Year=y,
            Income=current.Where(t=>t.Type==TransactionType.Income).Sum(t=>t.Amount),
            Expenses=current.Where(t=>t.Type==TransactionType.Expense).Sum(t=>t.Amount),
            Balance=(await records.Where(t=>t.Type==TransactionType.Income).SumAsync(t=>(decimal?)t.Amount) ?? 0) - (await records.Where(t=>t.Type==TransactionType.Expense).SumAsync(t=>(decimal?)t.Amount) ?? 0),
            Recent=await records.Include(t=>t.Category).OrderByDescending(t=>t.Date).ThenByDescending(t=>t.Id).Take(7).ToListAsync(),
            Categories=await db.Transactions.Where(t=>t.UserId==uid && t.Type==TransactionType.Expense && t.Date>=start && t.Date<end).GroupBy(t=>t.Category!.Name).Select(g=>new CategorySpend { Label=g.Key, Amount=g.Sum(x=>x.Amount) }).ToListAsync(),
            Budgets=await db.Budgets.Include(b=>b.Category).Where(b=>b.UserId==uid && b.Month==m && b.Year==y).Select(b=>new BudgetRowViewModel { Id=b.Id, Label=b.Category==null ? "Overall spending" : b.Category.Name, Limit=b.Limit, Spent=db.Transactions.Where(t=>t.UserId==uid && t.Type==TransactionType.Expense && t.Date.Month==m && t.Date.Year==y && (b.CategoryId==null || t.CategoryId==b.CategoryId)).Sum(t=>(decimal?)t.Amount) ?? 0 }).ToListAsync()
        };
        var trendStart = new DateTime(y,m,1).AddMonths(-5);
        var trendRows = await records.Where(t=>t.Date>=trendStart && t.Date<end).GroupBy(t=>new { t.Date.Year, t.Date.Month, t.Type }).Select(g=>new {g.Key.Year,g.Key.Month,g.Key.Type,Total=g.Sum(t=>t.Amount)}).ToListAsync();
        vm.Trends=Enumerable.Range(0,6).Select(i=>trendStart.AddMonths(i)).Select(d=>new MonthlyTrend { Label=d.ToString("MMM"), Income=trendRows.Where(r=>r.Year==d.Year&&r.Month==d.Month&&r.Type==TransactionType.Income).Sum(r=>r.Total), Expenses=trendRows.Where(r=>r.Year==d.Year&&r.Month==d.Month&&r.Type==TransactionType.Expense).Sum(r=>r.Total) }).ToList();
        return View(vm);
    }
}
