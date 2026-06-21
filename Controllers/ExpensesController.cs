namespace ExpenseTracker.Controllers;

using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Authorize]
public class ExpensesController : Controller
{
    private readonly ApplicationDbContext _db;

    public ExpensesController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(DateOnly? from, DateOnly? to, int? category, string? search)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var query = _db.Expenses.AsNoTracking().Where(e => e.UserId == userId);

        if (from.HasValue) query = query.Where(e => e.Date >= from.Value);
        if (to.HasValue) query = query.Where(e => e.Date <= to.Value);
        if (category.HasValue) query = query.Where(e => (int)e.Category == category.Value);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(e => e.Description != null && e.Description.Contains(search));

        var items = await query.OrderByDescending(e => e.Date).ThenByDescending(e => e.Id).ToListAsync();
        ViewBag.Total = items.Sum(e => e.Amount);
        ViewBag.From = from;
        ViewBag.To = to;
        ViewBag.Category = category;
        ViewBag.Search = search;
        return View(items);
    }

    public IActionResult Create()
    {
        ViewBag.Categories = Enum.GetValues(typeof(ExpenseCategory));
        return View(new Expense { Date = DateOnly.FromDateTime(DateTime.Today) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Expense model)
    {
        ModelState.Remove("UserId");
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = Enum.GetValues(typeof(ExpenseCategory));
            return View(model);
        }
        
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        model.UserId = userId;
        _db.Expenses.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Expense added successfully!";
        return RedirectToAction("Index", "Dashboard");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var item = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (item == null) return NotFound();
        ViewBag.Categories = Enum.GetValues(typeof(ExpenseCategory));
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Expense model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var item = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (item == null) return NotFound();

        ModelState.Remove("UserId");
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = Enum.GetValues(typeof(ExpenseCategory));
            return View(model);
        }

        item.Date = model.Date;
        item.Category = model.Category;
        item.Amount = model.Amount;
        item.Description = model.Description;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var item = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var item = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (item == null) return NotFound();
        _db.Expenses.Remove(item);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ExportCsv(DateOnly? from, DateOnly? to, int? category, string? search)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var query = _db.Expenses.AsNoTracking().Where(e => e.UserId == userId);
        if (from.HasValue) query = query.Where(e => e.Date >= from.Value);
        if (to.HasValue) query = query.Where(e => e.Date <= to.Value);
        if (category.HasValue) query = query.Where(e => (int)e.Category == category.Value);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(e => e.Description != null && e.Description.Contains(search));
        var items = await query.OrderBy(e => e.Date).ToListAsync();
        var lines = new List<string> { "Date,Category,Amount,Description" };
        lines.AddRange(items.Select(i => $"{i.Date:yyyy-MM-dd},{i.Category},{i.Amount},{(i.Description ?? "").Replace(',', ';')}"));
        var bytes = System.Text.Encoding.UTF8.GetBytes(string.Join("\n", lines));
        return File(bytes, "text/csv", "expenses.csv");
    }
}

