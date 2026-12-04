# Bank Management System (C# Windows Forms)
A Windows Forms bank management app in C# with SQL Server, built as a 3-tier solution.

## Origin
This is a C# re-implementation of the console C++ bank project taught in the ProgrammingAdvices roadmap (my C++ version is in a separate repo). I rebuilt it as a desktop app on SQL Server and extended it with departments, jobs and employee screens.

## Features
- Clients: add, find, edit, delete, list
- Users and permissions, with login register
- Deposit, withdraw and transfer between clients, with a transfer log
- Currencies: list, find, update rate, currency calculator
- Employees, departments and jobs
- Encryption helper for stored values

## Architecture
```
BankManagementSystem/    Windows Forms screens
BusinessLayer1/          business classes (cls*Business)
DataAccessLayer1/        SQL Server access (cls*DataAccess)
```

## Getting started
1. Clone the repo.
2. Create a SQL Server database named `BankSysdb`.
3. The app connects with Windows Authentication to the local server (`server=.`). Change the server name in `DataAccessLayer1/clsConnectionSettings.cs` if needed.
4. Open `BankManagementSystem.sln` in Visual Studio, restore packages and run.

## Status
Work in progress.

## Author
Ahmad AbdulRahim
