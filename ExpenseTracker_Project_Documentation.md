# Expense Tracker - Project Documentation
---
## 1. Project Overview
The **Expense Tracker** is a modern **ASP.NET Core MVC** web application built using **.NET 10.0**, designed to help users manage their personal daily expenses efficiently. The app features user authentication, expense management, monthly budgets, and interactive charts for data visualization.

---
## 2. Technologies & Libraries
| Category               | Technology/Library
|-------------------------|-------------------------------
| Framework               | ASP.NET Core MVC (.NET 10.0)
| Database                | Microsoft SQL Server (LocalDB)
| ORM                     | Entity Framework Core (EF Core)
| UI Framework            | Bootstrap 5
| Authentication          | ASP.NET Core Identity
| Charts                  | Chart.js
| Icons                   | Font Awesome 6
| Data Validation         | Data Annotations

---
## 3. Project Structure
```
ExpenseTracker/
├── Areas/
│   └── Data/           # EF Core, Identity, Database Migrations
├── Controllers/        # Request Handling & Business Logic
├── Models/             # Data Entities & ViewModels
│   └── ViewModels/     # Dashboard-specific models
├── Views/              # Razor Views (UI)
│   ├── Budget/         # Budget pages
│   ├── Dashboard/      # Dashboard with charts
│   ├── Expenses/       # Expense CRUD pages
│   ├── Home/           # Landing page & Privacy
│   └── Shared/         # Layout, Partials
├── wwwroot/            # Static assets (CSS, JS, images)
├── Program.cs          # Application Startup
└── appsettings.json    # Configuration (Connection Strings, etc.)
```

---
## 4. Database Models
### 4.1 ApplicationUser
- Represents a registered user
- Inherits from `IdentityUser` (ASP.NET Core Identity)
- Used for authentication/authorization

### 4.2 Expense
Represents a single expense record:
| Property      | Type               | Description
|---------------|--------------------|------------------------------
| `Id`          | `int`              | Primary Key
| `UserId`      | `string`           | Foreign Key to logged-in user
| `Date`        | `DateOnly`         | Date of the expense
| `Category`    | `ExpenseCategory`  | Enum (Food, Transport, etc.)
| `Amount`      | `decimal`          | Amount spent (0.01 - 100,000,000)
| `Description` | `string`           | Optional notes about the expense

### 4.3 MonthlyBudget
Tracks user's monthly spending limit:
| Property         | Type      | Description
|------------------|-----------|---------------------------------
| `Id`             | `int`     | Primary Key
| `UserId`         | `string`  | Foreign Key to user
| `Year`           | `int`     | Budget year (2000 - 2100)
| `Month`          | `int`     | Budget month (1 - 12)
| `MonthlyLimit`   | `decimal` | Maximum allowed spending

### 4.4 ExpenseCategory (Enum)
```csharp
public enum ExpenseCategory
{
    Food = 1,
    Transport = 2,
    Shopping = 3,
    Bills = 4,
    Entertainment = 5,
    Others = 6
}
```

### 4.5 DashboardViewModel
Combines data for the Dashboard view:
- `DashboardFilter`: Date range, category filter, search term
- `DashboardSummary`: Total Expenses, count of expenses
- `ExpenseRow`: List of recent expenses
- `CategoryTotal`: Total amount spent per category (for charts)
- `BudgetStatus`: Current budget, amount spent, and budget exceeded status

---
## 5. Controllers
### 5.1 HomeController
Handles the landing page and public views:
| Action    | Purpose
|-----------|-----------------------------------------
| `Index`   | Landing page (quick actions or login/register)
| `Privacy` | Privacy policy page
| `Error`   | Error page

### 5.2 ExpensesController (Requires Login)
Full CRUD operations for expenses:
| Action           | Purpose
|------------------|-----------------------------------------
| `Index`          | List expenses with filters/search
| `Create`         | Add new expense
| `Edit`           | Modify existing expense
| `Delete`         | Delete expense (with confirmation)
| `ExportCsv`      | Download expenses as CSV file

### 5.3 DashboardController (Requires Login)
Shows stats, charts, and budget status:
| Action       | Purpose
|--------------|-----------------------------------------
| `Index`      | Main dashboard with charts and stats
| `SetBudget`  | Update monthly budget

### 5.4 BudgetController (Requires Login)
Manages the monthly budget:
| Action       | Purpose
|--------------|-----------------------------------------
| `Index`      | Show budget form for current month
| `Index` POST | Save/update budget

---
## 6. Key Features
1. **User Authentication**: Register/Login via ASP.NET Core Identity
2. **Expense Management**: Add, Edit, Delete expenses
3. **Budget Tracking**: Set monthly limit and track spending
4. **Data Visualization**: Bar & Pie charts using Chart.js
5. **Filtering & Searching**: Filter expenses by date, category, search
6. **CSV Export**: Download expense data as CSV file
7. **Dark/Light Mode**: Persistent theme preference (localStorage)
8. **Responsive Design**: Works on desktop and mobile
9. **User Isolation**: Users can only see their own data

---
## 7. Application Startup (Program.cs)
Configures and runs the application:
1. Add EF Core with SQL Server
2. Add ASP.NET Core Identity
3. Add Controllers & Views
4. Configure Middleware Pipeline
5. Map Default Route (`Home/Index`)
6. Seed initial data (if needed)

---
## 8. Security Features
- **Authorization**: `[Authorize]` attribute on sensitive pages (requires login)
- **User Isolation**: All queries filter by `UserId`
- **CSRF Protection**: `[ValidateAntiForgeryToken]` attribute on POST requests
- **Input Validation**: Data Annotations & ModelState

---
## 9. Styling & UI Highlights
- Modern, clean design
- Gradient accents
- Collapsible sidebar
- Dark/Light mode toggle
- Smooth transitions
- Bootstrap card-based layout

---
## 10. How to Convert to DOCX
1. Open this file in **Microsoft Word** (Word can open .md files directly)
2. Or use an online tool like:
   - https://cloudconvert.com/md-to-docx
   - https://www.markdowntoword.com/
3. Save as a .docx file!