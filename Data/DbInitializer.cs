using Microsoft.EntityFrameworkCore;
using PersonalFinanceExpenseAnalyzer.Models;

namespace PersonalFinanceExpenseAnalyzer.Data;

public static class DbInitializer
{
    public static async Task SeedCategoriesAsync(ApplicationDbContext db, string userId)
    {
        if (await db.Categories.AnyAsync(c => c.UserId == userId)) return;
        var expenses = new[] { ("Food", "🍽"), ("Transportation", "🚆"), ("Shopping", "🛍"), ("Education", "📚"), ("Entertainment", "🎬"), ("Health", "✚"), ("Bills & Utilities", "⚡"), ("Rent", "⌂"), ("Travel", "✈"), ("Other", "◈") };
        var incomes = new[] { ("Salary", "↗"), ("Freelancing", "⌘"), ("Business", "▣"), ("Investments", "◉"), ("Gifts", "◇"), ("Other", "◈") };
        db.Categories.AddRange(expenses.Select(x => new Category { Name=x.Item1, Icon=x.Item2, Type=TransactionType.Expense, UserId=userId })
            .Concat(incomes.Select(x => new Category { Name=x.Item1, Icon=x.Item2, Type=TransactionType.Income, UserId=userId })));
        await db.SaveChangesAsync();
    }
}
