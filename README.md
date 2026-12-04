# Bank Management System (C# Windows Forms)
A Windows Forms bank management app in C# with SQL Server, built as a 3-tier solution.
This is the desktop version of the console bank system I first wrote in C++ while studying on the ProgrammingAdvices roadmap.

## Features
- Clients: add, find, edit, delete, list
- Users and permissions, with login register
- Deposit and transfer between clients
- Currencies: list, find, currency calculator
- Employees, departments and jobs data
- Encryption helper for stored values

## Architecture
```
BankManagementSystem/    Windows Forms screens
BusinessLayer1/          business classes (cls*Business)
DataAccessLayer1/        SQL Server access (cls*DataAccess)
```

## Getting started
1. Clone the repo.
2. Create a SQL Server database named `BankSysdb` and set your own connection string in `DataAccessLayer1/clsConnectionSettings.cs`.
3. Open `BankManagementSystem.sln` in Visual Studio, restore packages and run.

## Status
Work in progress.

## Author
Ahmad AbdulRahim
