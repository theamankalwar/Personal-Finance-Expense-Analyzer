using System.ComponentModel.DataAnnotations;
namespace PersonalFinanceExpenseAnalyzer.Models;
public class Category
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [Required, EnumDataType(typeof(TransactionType))] public TransactionType Type { get; set; }
    [StringLength(24)] public string Icon { get; set; } = "●";
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    public ICollection<FinanceTransaction> Transactions { get; set; } = new List<FinanceTransaction>();
}
