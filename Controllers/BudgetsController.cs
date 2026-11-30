using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceExpenseAnalyzer.Data;
using PersonalFinanceExpenseAnalyzer.Models;
using PersonalFinanceExpenseAnalyzer.ViewModels;

namespace PersonalFinanceExpenseAnalyzer.Controllers;
[Authorize]
public class BudgetsController(ApplicationDbContext db) : Controller
{
    private string Uid=>User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private async Task Fill(int? selected=null)=>ViewBag.Categories=new SelectList(await db.Categories.Where(c=>c.UserId==Uid&&c.Type==TransactionType.Expense).ToListAsync(),"Id","Name",selected);
    public async Task<IActionResult> Index(int? month,int? year){var now=DateTime.Today;int m=month??now.Month,y=year??now.Year;var rows=await db.Budgets.Include(b=>b.Category).Where(b=>b.UserId==Uid&&b.Month==m&&b.Year==y).ToListAsync();var result=rows.Select(b=>new BudgetRowViewModel{Id=b.Id,Label=b.Category==null?"Overall spending":b.Category.Name,Limit=b.Limit,Spent=db.Transactions.Where(t=>t.UserId==Uid&&t.Type==TransactionType.Expense&&t.Date.Month==m&&t.Date.Year==y&&(b.CategoryId==null||t.CategoryId==b.CategoryId)).Sum(t=>(decimal?)t.Amount)??0}).ToList();ViewBag.Month=m;ViewBag.Year=y;return View(result);}
    public async Task<IActionResult> Create(){await Fill();return View(new Budget{Month=DateTime.Today.Month,Year=DateTime.Today.Year});}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(Budget b){if(b.CategoryId.HasValue&&!await db.Categories.AnyAsync(c=>c.Id==b.CategoryId&&c.UserId==Uid&&c.Type==TransactionType.Expense))ModelState.AddModelError(nameof(b.CategoryId),"Select one of your expense categories.");if(await db.Budgets.AnyAsync(x=>x.UserId==Uid&&x.Month==b.Month&&x.Year==b.Year&&x.CategoryId==b.CategoryId))ModelState.AddModelError("CategoryId","A budget already exists for this period and scope.");if(!ModelState.IsValid){await Fill(b.CategoryId);return View(b);}b.UserId=Uid;db.Add(b);await db.SaveChangesAsync();return RedirectToAction(nameof(Index),new{month=b.Month,year=b.Year});}
    public async Task<IActionResult> Edit(int id){var b=await db.Budgets.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==Uid);if(b==null)return NotFound();await Fill(b.CategoryId);return View(b);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id,Budget b){if(id!=b.Id)return BadRequest();var current=await db.Budgets.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==Uid);if(current==null)return NotFound();if(b.CategoryId.HasValue&&!await db.Categories.AnyAsync(c=>c.Id==b.CategoryId&&c.UserId==Uid&&c.Type==TransactionType.Expense))ModelState.AddModelError(nameof(b.CategoryId),"Select one of your expense categories.");if(await db.Budgets.AnyAsync(x=>x.UserId==Uid&&x.Id!=id&&x.Month==b.Month&&x.Year==b.Year&&x.CategoryId==b.CategoryId))ModelState.AddModelError("CategoryId","A budget already exists for this period and scope.");if(!ModelState.IsValid){await Fill(b.CategoryId);return View(b);}current.Limit=b.Limit;current.Month=b.Month;current.Year=b.Year;current.CategoryId=b.CategoryId;await db.SaveChangesAsync();return RedirectToAction(nameof(Index),new{month=b.Month,year=b.Year});}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var b=await db.Budgets.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==Uid);if(b==null)return NotFound();db.Remove(b);await db.SaveChangesAsync();return RedirectToAction(nameof(Index),new{month=b.Month,year=b.Year});}
}
