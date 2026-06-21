namespace ExpenseTracker.Models;

using System.ComponentModel.DataAnnotations;

public class MonthlyBudget
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = "";

    [Range(2000, 2100)]
    public int Year { get; set; }

    [Range(1, 12)]
    public int Month { get; set; }

    [Range(0, 100000000)]
    public decimal MonthlyLimit { get; set; }
}

