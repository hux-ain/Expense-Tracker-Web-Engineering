namespace ExpenseTracker.Models.ViewModels;

public class DashboardViewModel
{
    public DashboardFilter Filter { get; set; } = new();
    public DashboardSummary Summary { get; set; } = new();
    public List<ExpenseRow> Expenses { get; set; } = new();
    public List<CategoryTotal> CategoryTotals { get; set; } = new();
    public BudgetStatus Budget { get; set; } = new();
}

public class DashboardFilter
{
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public int? Category { get; set; }
    public string? Search { get; set; }
}

public class DashboardSummary
{
    public decimal TotalExpenses { get; set; }
    public int ExpenseCount { get; set; }
}

public class ExpenseRow
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public ExpenseTracker.Models.ExpenseCategory Category { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}

public class CategoryTotal
{
    public ExpenseTracker.Models.ExpenseCategory Category { get; set; }
    public decimal Total { get; set; }
}

public class BudgetStatus
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal MonthlyLimit { get; set; }
    public decimal Spent { get; set; }
    public bool HasBudget { get; set; }
    public bool IsExceeded => HasBudget && MonthlyLimit > 0 && Spent > MonthlyLimit;
}

