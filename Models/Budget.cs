using System.ComponentModel.DataAnnotations;
namespace PersonalFinanceExpenseAnalyzer.Models;
public class Budget
{
    public int Id { get; set; }
    [Range(typeof(decimal), "0.01", "999999999.99")] public decimal Limit { get; set; }
    [Range(1, 12)] public int Month { get; set; }
    [Range(2000, 9999)] public int Year { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}
