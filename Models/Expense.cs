namespace ExpenseTracker.Models;

using System.ComponentModel.DataAnnotations;

public class Expense
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = "";

    [Required]
    public DateOnly Date { get; set; }

    [Required]
    public ExpenseCategory Category { get; set; }

    [Range(0.01, 100000000)]
    public decimal Amount { get; set; }

    [MaxLength(250)]
    public string? Description { get; set; }
}

