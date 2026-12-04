# Payroll Deductions Calculator

An ASP.NET Core web application that calculates Jamaican statutory payroll deductions (PAYE, NIS, NHT and Education Tax) for a list of employees, using the rates and thresholds published by Tax Administration Jamaica (TAJ).

> **Status: in progress.** The data model and deduction logic are built; tests, forms and reports are being added. See [Roadmap](#roadmap).

## What it does

- Stores employees with their TRN, name and monthly gross salary
- Calculates each employee's monthly statutory deductions and net pay
- Records each month's results as a payroll run, so past figures are preserved when rates change
- *(Planned)* Data-entry forms, CSV import and a monthly deductions report

## Tech stack

| Area | Technology |
| --- | --- |
| Language | C# |
| Web framework | ASP.NET Core MVC |
| Data access | Entity Framework Core |
| Database | SQLite |
| Testing | xUnit |

## Getting started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (latest LTS)
- Entity Framework CLI: `dotnet tool install --global dotnet-ef`

### Run it

```sh
git clone https://github.com/leahrob/payroll-deductions.git
cd payroll-deductions
dotnet ef database update --project PayrollDeductions.Web
dotnet run --project PayrollDeductions.Web
```

Then open the `http://localhost:...` address shown in the terminal.

### Run the tests

```sh
dotnet test
```

## Project structure

```
PayrollDeductions.Web/
├── Data/          # AppDbContext (Entity Framework)
├── Models/        # Employee, PayrollRun
├── Services/      # Deduction classes, PayrollCalculator, rate settings
├── Controllers/
├── Views/
└── appsettings.json   # payroll rates and thresholds
PayrollDeductions.Tests/   # xUnit tests
```

## Roadmap

- [x] Project setup, SQLite database and Entity Framework models
- [x] Deduction interface and PAYE, NIS, NHT and Education Tax classes
- [ ] Unit tests for validation, database rules and each deduction's thresholds
- [ ] Employee data-entry forms with validation
- [ ] CSV import with row-level error messages
- [ ] Monthly deductions report
- [ ] GitHub Actions to run the tests on every push

## Disclaimer

This is a portfolio project, not official payroll or tax software. Rates in `appsettings.json` reflect TAJ's published figures at the time of writing; always check [jamaicatax.gov.jm](https://www.jamaicatax.gov.jm) for current rates.