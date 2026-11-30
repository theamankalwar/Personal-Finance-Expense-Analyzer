using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceExpenseAnalyzer.Controllers;
using PersonalFinanceExpenseAnalyzer.Data;
using PersonalFinanceExpenseAnalyzer.Models;

namespace PersonalFinanceExpenseAnalyzer.Tests;

public class TransactionOwnershipTests
{
    [Fact]
    public async Task Owner_can_delete_their_transaction()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();
        await SeedAsync(db, "owner", 1);
        var controller = ControllerFor(db, "owner");

        var result = await controller.DeleteConfirmed(1);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Empty(await db.Transactions.ToListAsync());
    }

    [Fact]
    public async Task User_cannot_delete_another_users_transaction()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();
        await SeedAsync(db, "owner", 1);
        var controller = ControllerFor(db, "intruder");

        var result = await controller.DeleteConfirmed(1);

        Assert.IsType<NotFoundResult>(result);
        Assert.Single(await db.Transactions.ToListAsync());
    }

    private static TransactionsController ControllerFor(ApplicationDbContext db, string userId)
    {
        var controller = new TransactionsController(db);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], "test"))
            }
        };
        return controller;
    }

    private static async Task SeedAsync(ApplicationDbContext db, string userId, int transactionId)
    {
        db.Users.Add(new ApplicationUser { Id=userId, UserName=$"{userId}@example.invalid", NormalizedUserName=$"{userId.ToUpperInvariant()}@EXAMPLE.INVALID", Email=$"{userId}@example.invalid", NormalizedEmail=$"{userId.ToUpperInvariant()}@EXAMPLE.INVALID" });
        var category = new Category { Id=1, Name="Salary", Type=TransactionType.Income, UserId=userId };
        db.Categories.Add(category);
        db.Transactions.Add(new FinanceTransaction { Id=transactionId, Type=TransactionType.Income, Amount=1000m, Description="Test income", Date=DateTime.Today, PaymentMethod="UPI", UserId=userId, CategoryId=category.Id });
        await db.SaveChangesAsync();
    }
}
