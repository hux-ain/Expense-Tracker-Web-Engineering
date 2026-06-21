namespace ExpenseTracker.Controllers;

using ExpenseTracker.Data;
using ExpenseTracker.Models;
using ExpenseTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;

    public DashboardController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(DateOnly? from, DateOnly? to, int? category, string? search)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var model = new DashboardViewModel
        {
            Filter = new DashboardFilter
            {
                From = from,
                To = to,
                Category = category,
                Search = search
            }
        };

        var query = _db.Expenses.AsNoTracking().Where(e => e.UserId == userId);
        if (from.HasValue) query = query.Where(e => e.Date >= from.Value);
        if (to.HasValue) query = query.Where(e => e.Date <= to.Value);
        if (category.HasValue) query = query.Where(e => (int)e.Category == category.Value);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(e => e.Description != null && e.Description.Contains(search));

        var expenses = await query.OrderByDescending(e => e.Date).ThenByDescending(e => e.Id).Take(200).ToListAsync();
        model.Expenses = expenses.Select(e => new ExpenseRow
        {
            Id = e.Id,
            Date = e.Date,
            Category = e.Category,
            Amount = e.Amount,
            Description = e.Description
        }).ToList();

        // Debug logging to ensure data is being retrieved
        Console.WriteLine($"Dashboard: Retrieved {expenses.Count} expenses for user {userId}");

        model.Summary = new DashboardSummary
        {
            TotalExpenses = expenses.Sum(e => e.Amount),
            ExpenseCount = expenses.Count
        };

        model.CategoryTotals = expenses
            .GroupBy(e => e.Category)
            .Select(g => new CategoryTotal { Category = g.Key, Total = g.Sum(x => x.Amount) })
            .OrderByDescending(x => x.Total)
            .ToList();

        var now = DateTime.Today;
        var year = now.Year;
        var month = now.Month;
        var monthStart = new DateOnly(year, month, 1);
        var nextMonthStart = monthStart.AddMonths(1);
        var monthSpent = await _db.Expenses.AsNoTracking()
            .Where(e => e.UserId == userId && e.Date >= monthStart && e.Date < nextMonthStart)
            .SumAsync(e => (decimal?)e.Amount) ?? 0m;
        var budget = await _db.MonthlyBudgets.AsNoTracking()
            .FirstOrDefaultAsync(b => b.UserId == userId && b.Year == year && b.Month == month);

        model.Budget = new BudgetStatus
        {
            Year = year,
            Month = month,
            HasBudget = budget != null,
            MonthlyLimit = budget?.MonthlyLimit ?? 0m,
            Spent = monthSpent
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetBudget(decimal monthlyLimit)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        
        var now = DateTime.Today;
        var year = now.Year;
        var month = now.Month;
        var existing = await _db.MonthlyBudgets.FirstOrDefaultAsync(b => b.UserId == userId && b.Year == year && b.Month == month);
        if (existing == null)
        {
            _db.MonthlyBudgets.Add(new MonthlyBudget
            {
                UserId = userId,
                Year = year,
                Month = month,
                MonthlyLimit = monthlyLimit
            });
        }
        else
        {
            existing.MonthlyLimit = monthlyLimit;
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

