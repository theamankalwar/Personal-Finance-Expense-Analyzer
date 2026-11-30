using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceExpenseAnalyzer.Data;
using PersonalFinanceExpenseAnalyzer.Models;

namespace PersonalFinanceExpenseAnalyzer.Controllers;
[Authorize]
public class CategoriesController(ApplicationDbContext db) : Controller
{
    private string Uid=>User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    public async Task<IActionResult> Index()=>View(await db.Categories.Where(c=>c.UserId==Uid).OrderBy(c=>c.Type).ThenBy(c=>c.Name).ToListAsync());
    public IActionResult Create()=>View(new Category());
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(Category item){if(await db.Categories.AnyAsync(c=>c.UserId==Uid&&c.Name==item.Name&&c.Type==item.Type))ModelState.AddModelError(nameof(item.Name),"That category already exists.");if(!ModelState.IsValid)return View(item);item.UserId=Uid;db.Add(item);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var c=await db.Categories.FirstOrDefaultAsync(c=>c.Id==id&&c.UserId==Uid);return c==null?NotFound():View(c);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id,Category item){if(id!=item.Id)return BadRequest();var c=await db.Categories.FirstOrDefaultAsync(c=>c.Id==id&&c.UserId==Uid);if(c==null)return NotFound();if(await db.Categories.AnyAsync(x=>x.UserId==Uid&&x.Id!=id&&x.Name==item.Name&&x.Type==item.Type))ModelState.AddModelError(nameof(item.Name),"That category already exists.");if(c.Type!=item.Type&&(await db.Transactions.AnyAsync(t=>t.CategoryId==id&&t.UserId==Uid)||await db.Budgets.AnyAsync(b=>b.CategoryId==id&&b.UserId==Uid)))ModelState.AddModelError(nameof(item.Type),"The category type cannot change while transactions or budgets use it.");if(!ModelState.IsValid)return View(item);c.Name=item.Name;c.Type=item.Type;c.Icon=item.Icon;await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var c=await db.Categories.FirstOrDefaultAsync(c=>c.Id==id&&c.UserId==Uid);if(c==null)return NotFound();if(await db.Transactions.AnyAsync(t=>t.CategoryId==id&&t.UserId==Uid)||await db.Budgets.AnyAsync(b=>b.CategoryId==id&&b.UserId==Uid)){TempData["Error"]="This category is used by a transaction or budget. Remove those first.";return RedirectToAction(nameof(Index));}db.Remove(c);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
}
