namespace ExpenseTracker.Controllers;

using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Authorize]
public class BudgetController : Controller
{
    private readonly ApplicationDbContext _db;

    public BudgetController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var now = DateTime.Today;
        var year = now.Year;
        var month = now.Month;
        var existing = await _db.MonthlyBudgets.AsNoTracking()
            .FirstOrDefaultAsync(b => b.UserId == userId && b.Year == year && b.Month == month);

        return View(existing ?? new MonthlyBudget { Year = year, Month = month, MonthlyLimit = 0m });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(MonthlyBudget model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var now = DateTime.Today;
        var year = now.Year;
        var month = now.Month;

        ModelState.Remove("UserId");
        ModelState.Remove("Year");
        ModelState.Remove("Month");
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existing = await _db.MonthlyBudgets
            .FirstOrDefaultAsync(b => b.UserId == userId && b.Year == year && b.Month == month);
        if (existing == null)
        {
            model.UserId = userId;
            model.Year = year;
            model.Month = month;
            _db.MonthlyBudgets.Add(model);
        }
        else
        {
            existing.MonthlyLimit = model.MonthlyLimit;
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

