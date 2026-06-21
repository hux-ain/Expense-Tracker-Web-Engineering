namespace ExpenseTracker.Data;

using ExpenseTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class SeedData
{
    public static async Task InitializeAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var env = services.GetRequiredService<IWebHostEnvironment>();

        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        // Development demo user and sample data
        if (env.IsDevelopment())
        {
            var userMgr = services.GetRequiredService<UserManager<ApplicationUser>>();
            var demoEmail = "demo@local";
            var demoUser = await userMgr.Users.FirstOrDefaultAsync(u => u.Email == demoEmail);
            if (demoUser == null)
            {
                demoUser = new ApplicationUser
                {
                    UserName = demoEmail,
                    Email = demoEmail,
                    EmailConfirmed = true
                };
                await userMgr.CreateAsync(demoUser, "Demo@123");
            }

            if (!await db.Expenses.AnyAsync(e => e.UserId == demoUser.Id))
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                db.Expenses.AddRange(
                    new Expense { UserId = demoUser.Id, Date = today, Category = ExpenseCategory.Food, Amount = 12.50m, Description = "Lunch" },
                    new Expense { UserId = demoUser.Id, Date = today.AddDays(-1), Category = ExpenseCategory.Transport, Amount = 35m, Description = "Taxi" },
                    new Expense { UserId = demoUser.Id, Date = today.AddDays(-2), Category = ExpenseCategory.Shopping, Amount = 120m, Description = "Groceries" },
                    new Expense { UserId = demoUser.Id, Date = today.AddDays(-3), Category = ExpenseCategory.Bills, Amount = 60m, Description = "Internet bill" },
                    new Expense { UserId = demoUser.Id, Date = today.AddDays(-4), Category = ExpenseCategory.Entertainment, Amount = 25m, Description = "Movie" },
                    new Expense { UserId = demoUser.Id, Date = today.AddDays(-5), Category = ExpenseCategory.Others, Amount = 15m, Description = "Misc" }
                );

                var now = DateTime.Today;
                db.MonthlyBudgets.Add(new MonthlyBudget
                {
                    UserId = demoUser.Id,
                    Year = now.Year,
                    Month = now.Month,
                    MonthlyLimit = 500m
                });
                await db.SaveChangesAsync();
            }
        }
    }
}

