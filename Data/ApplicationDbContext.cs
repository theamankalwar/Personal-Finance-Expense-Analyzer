using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceExpenseAnalyzer.Models;

namespace PersonalFinanceExpenseAnalyzer.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<FinanceTransaction> Transactions => Set<FinanceTransaction>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Budget> Budgets => Set<Budget>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<FinanceTransaction>().Property(x => x.Amount).HasPrecision(18, 2);
        builder.Entity<Budget>().Property(x => x.Limit).HasPrecision(18, 2);
        builder.Entity<FinanceTransaction>().HasIndex(x => new { x.UserId, x.Date });
        builder.Entity<Category>().HasIndex(x => new { x.UserId, x.Name, x.Type }).IsUnique();
        builder.Entity<Budget>().HasIndex(x => new { x.UserId, x.Month, x.Year, x.CategoryId }).IsUnique();
        builder.Entity<FinanceTransaction>().HasOne(x => x.Category).WithMany(x => x.Transactions).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<FinanceTransaction>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Category>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Budget>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Budget>().HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Cascade);
    }
}
