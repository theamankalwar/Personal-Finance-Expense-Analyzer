# Personal Finance & Expense Analyzer

Ledgerly is an ASP.NET Core MVC application for tracking personal income, expenses, categories, monthly budgets, and financial trends. It uses ASP.NET Core Identity for sign in and user ownership, Entity Framework Core with SQLite for local storage, Bootstrap for responsive pages, and Chart.js for charts. Indian Rupees are used throughout.

## Objectives and features

- Register, sign in, sign out, and manage an Identity account.
- Keep transactions, categories, and budgets scoped to the signed-in user.
- Add, inspect, edit, delete, search, filter, and sort income and expense records.
- Start with default expense and income categories; create custom categories.
- Set overall and category monthly spending limits, with progress and overspend indicators.
- Review balance, monthly income and expenses, savings, recent transactions, and six-month trends.
- Filter annual/monthly reports and export safely escaped CSV transaction records.
- Use responsive desktop, tablet, and mobile layouts.

## Technology

- .NET 10 / ASP.NET Core MVC and Razor Pages Identity
- Entity Framework Core 10 and SQLite
- Bootstrap 5, custom CSS, Chart.js
- xUnit calculation tests

## Requirements

- .NET 10 SDK (the solution was created with SDK 10.0.302)
- Visual Studio 2026 with the ASP.NET and web development workload, or the .NET CLI

## Project structure

```text
Controllers/       Dashboard, transactions, categories, budgets, reports
Data/              EF Core context, initializer, migrations
Models/            User, transaction, category, budget, transaction type
Services/          Financial calculation helpers
ViewModels/        Dashboard and budget presentation models
Views/             MVC Razor views
Areas/Identity/    ASP.NET Core Identity UI
tests/             xUnit tests for financial calculations
```

## Run locally

1. Open `PersonalFinanceExpenseAnalyzer.sln` in Visual Studio 2026, or open this directory in a terminal.
2. Restore packages and the local EF CLI: `dotnet restore` and `dotnet tool restore`.
3. Apply migrations: `dotnet ef database update` (or run the app; migrations are applied at startup).
4. Start the app: `dotnet run --launch-profile https`.
5. Open the URL printed by the CLI. The HTTPS launch profile uses `https://localhost:7219`; HTTP is available at `http://localhost:5174`.
6. Register an account. Categories are initialized on the first authenticated dashboard visit; no financial demo transactions are inserted.

SQLite data is stored in `app.db` in the application content directory. Override `ConnectionStrings:DefaultConnection` in user secrets or environment configuration to choose another path. Do not commit real financial data.

## Migrations

Migration source files are under `Data/Migrations`. To create a migration after changing the model, run:

```sh
dotnet ef migrations add DescribeYourChange
dotnet ef database update
```

The app calls `Database.MigrateAsync()` at startup so a local database is ready automatically.

## Tests

```sh
dotnet test PersonalFinanceExpenseAnalyzer.sln
```

The automated tests cover balance, savings rate, budget usage, and transaction deletion ownership. A browser smoke check exercised registration, category seeding, transaction creation/editing, budget creation, dashboard/report totals, and CSV download. Automated browser coverage for the remaining form and filter paths would be a useful extension.

## Screenshots

Add screenshots of the dashboard, transactions, budgets, and reports here after running the app.

## Future improvements

- Add integration tests for Identity and cross-user authorization.
- Add recurring transactions, scheduled reminders, and configurable currencies.
- Add PDF report generation and downloadable chart images.
- Add explicit account deletion and data export controls.
