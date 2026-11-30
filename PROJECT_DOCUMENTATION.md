# Project Documentation: Personal Finance & Expense Analyzer

## Problem statement

People often record spending across several apps, messages, and bank statements. This makes it difficult to see how much money remains, identify spending patterns, or keep monthly limits. The project provides one local web application for maintaining and reviewing those records.

## Proposed system

The user creates an account and records income and expenses against a category. The dashboard summarizes a selected month and compares it with recent months. Users can define overall or category budgets, inspect reports, and export their transaction history as CSV. SQLite keeps setup simple for a local demonstration.

## Architecture

The application follows MVC. Controllers handle HTTP requests and authorization, EF Core maps entities to SQLite, and Razor views render responsive pages. ASP.NET Core Identity handles registration, password hashing, login, logout, and account management. A small calculation service holds reusable balance, savings-rate, and budget-usage formulas. The dashboard queries its data from the signed-in user's records. Chart.js renders data serialized from those queries.

## Database entities and relationships

- **ApplicationUser** extends Identity's user and is the owner for financial records.
- **Category** stores a name, income/expense type, icon, and owner. A user can have many categories.
- **FinanceTransaction** stores type, decimal amount, description, date, payment method, notes, owner, and category. A user and category can each be associated with many transactions.
- **Budget** stores a decimal limit, month/year, owner, and optional category. A missing category represents the overall monthly limit.

Amounts use decimal precision. User/date and user/category indexes support common queries. Category deletion is blocked when a transaction uses it; budget references are removed with their category. Ownership checks are applied in controller queries and update actions.

## Main modules

1. **Authentication:** Identity account registration/login/logout and account management.
2. **Dashboard:** all-time balance, selected-month totals and savings, six-month cash-flow chart, category distribution, recent transactions, and budget progress.
3. **Transactions:** create/read/update/delete, search, transaction type/category/date filters, and date/amount sorting.
4. **Categories:** seeded defaults and custom category creation, editing, and safe deletion.
5. **Budgets:** overall and category monthly limits, spending progress, and over-budget messaging.
6. **Reports:** month/year filters, income/expense/savings totals, savings rate, category ranking, and CSV download.

## Application workflow

1. A visitor registers or signs in through Identity.
2. The authenticated dashboard initializes default categories for that account if it has none.
3. The user records transactions and optionally creates categories and budgets.
4. The dashboard and reports calculate summaries from the current user's SQLite records.
5. The user may export filtered transactions to CSV.

## Advantages

- Runs locally without a separate database server.
- Uses established authentication and ORM components.
- Separates user data and checks ownership on record operations.
- Shows clear category and month-based summaries in a responsive interface.
- CSV output quotes fields and prefixes formula-like cells to reduce spreadsheet formula injection.

## Limitations

- This is a local educational application, not a hosted banking integration or audited accounting system.
- The app currently supports INR and one currency per installation.
- Charts load Chart.js from a CDN, so charts need internet access in the browser.
- The provided automated tests cover calculations; manual browser flows and cross-account scenarios should be exercised before a formal demonstration.
- Default categories initialize the first time the new user reaches the dashboard after registration.

## Future scope

Recurring transactions, scheduled budget notifications, multi-currency conversion, integration tests, PDF exports, and optional cloud deployment can extend the project.
