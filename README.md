# Personal Expense Tracker

A full-featured, responsive personal finance and expense management web application built with **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server**. Designed with a clean Service-Layer architecture to help users track daily income and expenses, manage monthly category budgets, and analyze spending habits in real time.

---

## Key Features

- **Interactive Financial Dashboard**
  - Real-time calculation of **Current Balance** based on configurable **Starting Money** (`InitialBalance`), **Total Income**, and **Total Expense**.
  - Automatic **Savings Rate (%)** indicator to measure financial health.
  - **Quick Add Income Modal** directly from the Dashboard to record new income sources without leaving the main screen.
  - Interactive **Expenses by Category** doughnut chart powered by **Chart.js**.
  - Overview of recent transactions with instant visual indicators.

- **Comprehensive Transaction Management**
  - Full **CRUD** (Create, Read, Update, Delete) support for income and expense records.
  - Multi-parameter filtering by **Category** and **Date Range** (`From` / `To`).
  - One-click **Export to CSV** for filtered or complete transaction history (with UTF-8 BOM support for seamless opening in Excel).

- **Custom Categories**
  - Create and manage personalized **Income** and **Expense** categories.
  - Built-in validation preventing duplicate category names and protecting categories actively linked to existing transactions or budgets.

- **Monthly Budget Tracking**
  - Set monthly spending limits per expense category.
  - Dynamic **Progress Bars** displaying real-time budget utilization percentages and visual alerts when approaching or exceeding limits.

---

## Tech Stack & Architecture

- **Backend:** C#, .NET 8 / .NET 9, ASP.NET Core MVC
- **Database & ORM:** SQL Server, Entity Framework Core (Code-First Migrations)
- **Frontend:** Razor Views, Bootstrap 5, Chart.js
- **Architecture:**
  - **Service Layer Pattern:** Business logic and database operations are decoupled from controllers via `ITransactionService`, `IBudgetService`, and `ICategoryService`.
  - **ViewModels & Data Annotations:** Strongly typed models with server-side and client-side validation (`AntiForgeryToken`, model validation).
  - **Optimized Queries:** Uses `AsNoTracking()` for read-heavy dashboard and reporting queries.

---

## Project Structure

ExpenseTracker/
├── Controllers/
│   ├── HomeController.cs          # Dashboard, Initial Balance setup, Quick Add Income
│   ├── TransactionsController.cs  # Transaction CRUD, Filtering, CSV Export
│   ├── BudgetsController.cs       # Monthly budget management
│   └── CategoriesController.cs    # Custom category management
├── Data/
│   └── AppDbContext.cs            # EF Core DbContext & entity configurations
├── Models/
│   ├── Entities/                  # Transaction, Category, Budget, AccountSetting
│   ├── Enums/                     # TransactionType (Income, Expense)
│   └── ViewModels/                # Strongly-typed ViewModels for Views & Forms
├── Services/
│   ├── ITransactionService.cs & TransactionService.cs
│   ├── IBudgetService.cs & BudgetService.cs
│   └── ICategoryService.cs & CategoryService.cs
└── Views/                         # Responsive Razor Views (Bootstrap 5 + Chart.js)

---

## Getting Started

### Prerequisites
- .NET SDK (8.0 or later)
- SQL Server / SQL Server Express or LocalDB
- Visual Studio 2022 or VS Code

### Installation & Setup

1. Clone the repository:
   git clone [git clone https://github.com/DavChingilyan/ExpenseTracker.git](https:github.com/DavChingilyan/ExpenseTracker.git)
   cd ExpenseTracker

2. Configure the Database Connection:
   Open `appsettings.json` and update the `DefaultConnection` string to match your local SQL Server instance:
   `"DefaultConnection": "Server=.;Database=ExpenseTrackerDb;Trusted_Connection=True;TrustServerCertificate=True;"`

3. Apply EF Core Migrations:
   Run `dotnet ef database update` in the Package Manager Console or terminal.

4. Run the Application:
   Run `dotnet run` and open the local URL shown in the terminal (e.g., `https://localhost:7001`). On first launch, configure your **Starting Money** and currency to access the Dashboard.
