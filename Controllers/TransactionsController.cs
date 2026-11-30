using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceExpenseAnalyzer.Data;
using PersonalFinanceExpenseAnalyzer.Models;

namespace PersonalFinanceExpenseAnalyzer.Controllers;

[Authorize]
public class TransactionsController(ApplicationDbContext db) : Controller
{
    private string Uid => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private async Task CategoriesAsync(int? selected=null) => ViewBag.Categories = new SelectList(await db.Categories.Where(c=>c.UserId==Uid).OrderBy(c=>c.Type).ThenBy(c=>c.Name).ToListAsync(), "Id", "Name", selected);
    public async Task<IActionResult> Index(string? q, TransactionType? type, int? categoryId, DateTime? from, DateTime? to, string sort="date")
    {
        var query=db.Transactions.Include(t=>t.Category).Where(t=>t.UserId==Uid);
        if(!string.IsNullOrWhiteSpace(q)) query=query.Where(t=>t.Description.Contains(q)|| (t.Notes!=null&&t.Notes.Contains(q)));
        if(type.HasValue) query=query.Where(t=>t.Type==type);
        if(categoryId.HasValue) query=query.Where(t=>t.CategoryId==categoryId);
        if(from.HasValue) query=query.Where(t=>t.Date>=from.Value.Date);
        if(to.HasValue) query=query.Where(t=>t.Date<to.Value.Date.AddDays(1));
        query=sort=="amount" ? query.OrderByDescending(t=>t.Amount) : query.OrderByDescending(t=>t.Date).ThenByDescending(t=>t.Id);
        ViewBag.Query=q; ViewBag.Type=type; ViewBag.CategoryId=categoryId; ViewBag.From=from?.ToString("yyyy-MM-dd"); ViewBag.To=to?.ToString("yyyy-MM-dd"); ViewBag.Sort=sort;
        ViewBag.CategoryOptions=new SelectList(await db.Categories.Where(c=>c.UserId==Uid).ToListAsync(),"Id","Name",categoryId);
        return View(await query.ToListAsync());
    }
    public async Task<IActionResult> Create(){ await CategoriesAsync(); return View(new FinanceTransaction()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FinanceTransaction item){ if(!await db.Categories.AnyAsync(c=>c.Id==item.CategoryId&&c.UserId==Uid&&c.Type==item.Type)) ModelState.AddModelError(nameof(item.CategoryId),"Choose a category matching the transaction type."); if(!ModelState.IsValid){await CategoriesAsync(item.CategoryId);return View(item);} item.UserId=Uid; item.Date=item.Date.Date; db.Add(item); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id){var item=await db.Transactions.FirstOrDefaultAsync(t=>t.Id==id&&t.UserId==Uid);if(item==null)return NotFound();await CategoriesAsync(item.CategoryId);return View(item);}
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FinanceTransaction item){if(id!=item.Id)return BadRequest();var current=await db.Transactions.FirstOrDefaultAsync(t=>t.Id==id&&t.UserId==Uid);if(current==null)return NotFound();if(!await db.Categories.AnyAsync(c=>c.Id==item.CategoryId&&c.UserId==Uid&&c.Type==item.Type))ModelState.AddModelError(nameof(item.CategoryId),"Choose a category matching the transaction type.");if(!ModelState.IsValid){await CategoriesAsync(item.CategoryId);return View(item);}current.Type=item.Type;current.Amount=item.Amount;current.Description=item.Description;current.Date=item.Date.Date;current.PaymentMethod=item.PaymentMethod;current.Notes=item.Notes;current.CategoryId=item.CategoryId;await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Details(int id){var t=await db.Transactions.Include(x=>x.Category).FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==Uid);return t==null?NotFound():View(t);}
    public async Task<IActionResult> Delete(int id){var t=await db.Transactions.Include(x=>x.Category).FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==Uid);return t==null?NotFound():View(t);}
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id){var t=await db.Transactions.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==Uid);if(t==null)return NotFound();db.Remove(t);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
}
