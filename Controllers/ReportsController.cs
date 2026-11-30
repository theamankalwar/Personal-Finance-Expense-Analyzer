using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceExpenseAnalyzer.Data;
using PersonalFinanceExpenseAnalyzer.Models;
using PersonalFinanceExpenseAnalyzer.Services;

namespace PersonalFinanceExpenseAnalyzer.Controllers;
[Authorize]
public class ReportsController(ApplicationDbContext db):Controller
{
    private string Uid=>User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    public async Task<IActionResult> Index(int? year,int? month){int y=year??DateTime.Today.Year;var q=db.Transactions.Include(t=>t.Category).Where(t=>t.UserId==Uid&&t.Date.Year==y);if(month is >=1 and <=12)q=q.Where(t=>t.Date.Month==month);var tx=await q.ToListAsync();ViewBag.Year=y;ViewBag.Month=month;
        var income=tx.Where(t=>t.Type==TransactionType.Income).Sum(t=>t.Amount);var expenses=tx.Where(t=>t.Type==TransactionType.Expense).Sum(t=>t.Amount);
        ViewBag.Income=income;ViewBag.Expenses=expenses;ViewBag.Savings=FinanceCalculator.Balance(income,expenses);ViewBag.SavingsRate=FinanceCalculator.SavingsRate(income,expenses);
        ViewBag.ByCategory=tx.Where(t=>t.Type==TransactionType.Expense).GroupBy(t=>t.Category!.Name).Select(g=>new {Name=g.Key,Total=g.Sum(t=>t.Amount)}).OrderByDescending(x=>x.Total).ToList();
        ViewBag.Months=Enumerable.Range(1,12).Select(m=>new {Month=m,Income=tx.Where(t=>t.Type==TransactionType.Income&&t.Date.Month==m).Sum(t=>t.Amount),Expenses=tx.Where(t=>t.Type==TransactionType.Expense&&t.Date.Month==m).Sum(t=>t.Amount)}).ToList();return View();}
    public async Task<IActionResult> Export(DateTime? from,DateTime? to,TransactionType? type){var q=db.Transactions.Include(t=>t.Category).Where(t=>t.UserId==Uid);if(from.HasValue)q=q.Where(t=>t.Date>=from.Value.Date);if(to.HasValue)q=q.Where(t=>t.Date<to.Value.Date.AddDays(1));if(type.HasValue)q=q.Where(t=>t.Type==type);var rows=await q.OrderBy(t=>t.Date).ToListAsync();static string Csv(string? s){s??="";if(s.Length>0&&"=+-@\t\r".Contains(s[0]))s="'"+s;return "\""+s.Replace("\"","\"\"")+"\"";}var sb=new StringBuilder("Date,Type,Description,Category,Payment Method,Amount (INR),Notes\r\n");foreach(var t in rows)sb.AppendLine(string.Join(',',Csv(t.Date.ToString("yyyy-MM-dd")),Csv(t.Type.ToString()),Csv(t.Description),Csv(t.Category?.Name),Csv(t.PaymentMethod),Csv(t.Amount.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)),Csv(t.Notes)));return File(new UTF8Encoding(true).GetBytes(sb.ToString()),"text/csv; charset=utf-8",$"transactions-{DateTime.Today:yyyyMMdd}.csv");}
}
