using System.ComponentModel.DataAnnotations;
namespace PersonalFinanceExpenseAnalyzer.Models;
public class FinanceTransaction
{
    public int Id { get; set; }
    [Required, EnumDataType(typeof(TransactionType))] public TransactionType Type { get; set; }
    [Range(typeof(decimal), "0.01", "999999999.99")] public decimal Amount { get; set; }
    [Required, StringLength(120)] public string Description { get; set; } = "";
    [DataType(DataType.Date)] public DateTime Date { get; set; } = DateTime.Today;
    [Required, StringLength(40)] public string PaymentMethod { get; set; } = "UPI";
    [StringLength(500)] public string? Notes { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Range(1, int.MaxValue)] public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
