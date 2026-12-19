# EL SHOROUK BANK

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)
![SQL Server](https://img.shields.io/badge/Microsoft%20SQL%20Server-Express-CC2927)

An educational internal banking management system built with **C# Windows Forms** and **Microsoft SQL Server**. It is designed to be used by bank employees to serve customers: a customer can register, log in, view account balances, deposit, withdraw, transfer money, and manage their accounts.

> **Academic context:** developed as a university course project at **El Shorouk Academy, Higher Institute for Computer & Information Technology, Cyber Security Department**, for the course **Introduction to Database**, **2026–2027, First Semester**.

---

## Table of Contents

- [Project Overview](#project-overview)
- [Objectives](#objectives)
- [Features](#features)
- [Technologies Used](#technologies-used)
- [Application Workflow](#application-workflow)
- [System Architecture](#system-architecture)
- [Database Design](#database-design)
- [Security Implementation](#security-implementation)
- [Project Structure](#project-structure)
- [Installation and Setup](#installation-and-setup)
- [Database Configuration](#database-configuration)
- [Usage Instructions](#usage-instructions)
- [Presentation](#presentation)
- [Known Limitations](#known-limitations)
- [Future Improvements](#future-improvements)
- [Contributors](#contributors)
- [License](#license)

---

## Project Overview

EL SHOROUK BANK is a Windows desktop application written in C#. It connects to a Microsoft SQL Server database named `BANK` through ADO.NET. The application uses six forms: a login form, a registration form, a customer dashboard, deposit and withdraw dialogs, and a settings window.

The database stores banks, branches, employees, departments, customers, accounts, and passwords. Only the customer-facing part is implemented in the application; the employee and department tables exist in the schema but are not used by the application yet.

## Objectives

- Apply relational database design: entities, relationships, primary and foreign keys, and constraints.
- Connect a desktop application to SQL Server using ADO.NET, parameterized queries, and SQL transactions.
- Implement common banking operations: registration, login, deposits, withdrawals, transfers, and password changes.

## Features

### Implemented

| Feature | Description |
|---|---|
| Customer registration | Creates a new customer and their first account in a selected branch. Validates the 14-digit national ID, Egyptian mobile numbers, names, P.O. Box, and ZIP code. Supports an optional second phone number. |
| Second account for an existing customer | If the national ID already exists, the registration form adds a new account, after checking that the entered details match the existing customer. A customer can have up to 5 accounts (enforced in the application). |
| Customer login | Logs in with the customer's name and the account password. |
| Customer dashboard | Shows the welcome name, the current account number, and the current balance. |
| Deposit | Adds money to the current account after password verification. The account balance cannot exceed 1,000,000 EGP through deposits. |
| Withdraw | Withdraws money from the current account after password verification. The withdrawal cannot exceed the available balance. |
| Transfer | Transfers money to another account by account number after password verification. Uses a SQL transaction. |
| Account settings | Shows the customer's profile and account information, and lets the customer switch between their accounts. |
| Change password | Changes the password of the current account after verifying the old password. |
| Logout | Returns to the login screen after confirmation. |

### Not Implemented

| Feature | Status |
|---|---|
| Transaction history | Placeholder only. The button shows a "coming soon" message. There is no transaction table. |
| Employee management | Tables exist in the schema, but no screens or code use them. |
| Department management | Tables exist in the schema, but no screens or code use them. |
| Account creation from the dashboard | Accounts are created only during registration. |
| Full list of all accounts with balances | The application shows one account at a time. |

## Technologies Used

| Category | Technology |
|---|---|
| Language | C# |
| UI framework | Windows Forms |
| Runtime | .NET Framework 4.8 |
| Database | Microsoft SQL Server (Express edition, instance `SQLEXPRESS`) |
| Data access | ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlTransaction`) |
| Tools | Visual Studio, SQL Server Management Studio (SSMS) |

## Application Workflow

```
Login (Form1) ──► Create Account (Form2) ──► back to Login
   │
   ▼
Customer Dashboard (Form3)
   ├── Transfer Money (inline panel on Form3)
   ├── Deposit (Form4, modal)
   ├── Withdraw (Form5, modal)
   ├── Settings (Form6, modal)
   │      ├── Account Information
   │      ├── Change Account
   │      └── Change Password
   ├── Transaction History (placeholder)
   └── Logout ──► back to Login
```

## System Architecture

The application has a simple two-layer structure:

- **Presentation layer:** six Windows Forms (`Form1` to `Form6`) with their Designer files.
- **Data layer:** ADO.NET code inside each form, and two typed DataSets (`BANKDataSet` and `BANKDataSet1`) generated by Visual Studio.

Each form contains its own SQL queries and connection string. There is no separate business or repository layer.

## Database Design

The database is named **`BANK`**. The schema has **10 tables**.

### Tables

| Table | Purpose | Primary key |
|---|---|---|
| `Bank` | Bank name | `Name` |
| `Branch` | Bank branches | `Number` |
| `Branch_Phones` | Phone numbers of each branch | (`Branch_Number`, `Phone`) |
| `Department` | Departments (not used by the application yet) | `ID` |
| `Employee` | Employees (not used by the application yet) | `ID` |
| `Employee_Phones` | Phone numbers of each employee | (`Emp_Id`, `Phone`) |
| `Customer` | Customers | `SSN` |
| `Customer_Phones` | Phone numbers of each customer | (`Customer_SSN`, `Phone`) |
| `Account` | Bank accounts | (`AccountNumber`, `Branch_Number`) |
| `Password` | Account passwords | (`AccountNumber`, `Branch_Number`) |

### Relationships

- A **bank** has many **branches**. Each branch belongs to one bank.
- A **bank** has many **employees**. Each employee works for one bank.
- A **department** has many **employees**. Each employee belongs to one department.
- An **employee** can be linked to many **accounts** (`Account.Emp_Id`, optional).
- A **branch** has many **accounts**. An account depends on its branch (`ON DELETE CASCADE`).
- A **customer** can own many **accounts**. Each account belongs to one customer.
- Each **account** has exactly one **password** row.

### Constraints

- `Account.Balance` has a default of `0.00` and a `CHECK (Balance >= 0)` constraint.
- Phone numbers are stored in separate tables, so each customer or branch can have several numbers.
- Foreign keys use `ON DELETE CASCADE`, `NO ACTION`, or `SET NULL`, depending on the relationship.

## Security Implementation

**Implemented:**

- **Parameterized SQL queries.** All queries use `SqlParameter` or `Parameters.Add`. No query is built by joining user input into the SQL text.
- **Account ownership checks.** Account queries filter by the customer's national ID, so a customer can access only their own accounts.
- **SQL transactions.** Registration, deposit, withdrawal, transfer, and password change run inside transactions and roll back on error.
- **Isolation levels.** Registration and withdrawal use `Serializable`. Other operations use the default isolation level.
- **Balance guards.** Withdrawals and transfers check the balance in the same `UPDATE` statement.
- **Input validation.** The application validates the national ID (14 digits), Egyptian phone numbers, names, and numeric fields before saving.

**Not implemented:**

- Passwords are **stored and compared as plain text** in the `Password` table. They are not hashed or encrypted.
- The initial password of a new account is the customer's national ID.
- Switching between accounts in the settings window does not ask for a password.
- There is no login lockout after repeated failed attempts.
- Financial operations are not logged to an audit table.

## Project Structure

```
EL-SHOROUK-BANK/
├── README.md
├── LICENSE
├── .gitignore
├── WindowsFormsApp.slnx
├── WindowsFormsApp/
│   ├── WindowsFormsApp.csproj
│   ├── Program.cs
│   ├── Form1.cs ... Form6.cs            (forms and their logic)
│   ├── Form1.Designer.cs ... Form6.Designer.cs
│   ├── Form1.resx ... Form6.resx
│   ├── BANKDataSet.xsd / BANKDataSet1.xsd   (typed DataSets)
│   ├── App.config
│   └── Properties/
├── database/
│   └── SQLQuery1.sql                    (creates the BANK database and tables)
└── docs/
    └── El_Shorouk_Bank_Presentation_with_CSharp_Code.html
```

## Installation and Setup

### Requirements

- Windows 10 or later
- Visual Studio with the **.NET desktop development** workload and support for **.NET Framework 4.8**
- SQL Server Express (instance name `SQLEXPRESS`)
- SQL Server Management Studio (SSMS)

### Steps

1. Clone the repository:
   ```bash
   git clone https://github.com/<your-username>/EL-SHOROUK-BANK.git
   ```
2. Open `WindowsFormsApp.slnx` in Visual Studio.
3. Create the database (see [Database Configuration](#database-configuration)).
4. Build the solution with **Build → Build Solution**.
5. Press **F5** to run the application.

## Database Configuration

The forms connect to the instance **`.\SQLEXPRESS`** with Windows Authentication:

```
Data Source=.\SQLEXPRESS;Initial Catalog=BANK;Integrated Security=True;Encrypt=True;TrustServerCertificate=True
```

The application will not run unless the `BANK` database exists on that instance.

### Running the SQL script

The script must be run **section by section**, in order, not as one block:

1. Run the first section, which creates the `BANK` database, switches to it, and creates the `Bank` table.
2. Insert the `EL SHOROUK BANK` row into `Bank` **before** inserting any branches. Each branch references this bank, so the branch rows fail if the bank row does not exist yet.
3. Create the `Branch` table and insert its rows.
4. Run the remaining sections: `Branch_Phones`, `Department`, `Employee`, `Employee_Phones`, `Customer`, `Customer_Phones`, `Account`, and `Password`.

The script creates three branches: Alexandria, Giza, and Cairo.

> **Note:** the application's configuration files (`App.config` and `Settings.settings`) use `localhost` as the server name, while the forms use `.\SQLEXPRESS`. The forms are the code that actually connects to the database.

## Usage Instructions

1. **Create an account.** Click **Create Account**, fill in the form, choose a branch and an account type (Saving or Checking), and click **Sign Up**. The application shows the account number and the initial password.
2. **Log in.** Enter the customer name and the password, then click **Login**.
3. **Deposit or withdraw.** Click **Deposit** or **Withdraw**, enter an amount and your account password, and confirm.
4. **Transfer money.** Click **Transfer Money**, enter the receiver's account number, the amount (up to two decimal places), and your password, then click **Confirm Transfer**.
5. **Manage accounts.** Click **Settings** to view account information, switch accounts, or change the password.
6. **Log out.** Click **Logout** and confirm.

## Presentation

The project presentation is in `docs/El_Shorouk_Bank_Presentation_with_CSharp_Code.html`. GitHub displays HTML files as source code, so download the file and open it in a web browser on your computer to view the slides.

## Known Limitations

- Passwords are stored in plain text, and the initial password is the customer's national ID.
- Login uses the customer name rather than a unique identifier. If two customers share a name and a password, the application may open an unexpected account.
- The transaction history button is a placeholder.
- Transfers can raise an account balance above the 1,000,000 EGP limit that applies to deposits.
- The registration form loads every customer record from the database each time it opens, although the data is not displayed.
- The application uses different server names in different files (`.\SQLEXPRESS` in the forms, `localhost` in `App.config` and `Settings.settings`).
- The SQL script must be run section by section, because the branch rows depend on the bank row.
- Employee and department tables are created but not used.
- The application has not been formally tested in a documented test plan.

## Future Improvements

- Hash passwords with a salted, slow algorithm such as PBKDF2, bcrypt, or Argon2, and stop storing plain text.
- Log in with a unique account number or customer identifier instead of the name.
- Implement transaction history with a dedicated transactions table.
- Apply the same balance limit to transfers as to deposits, or document the difference.
- Ask for the password before switching accounts.
- Move connection strings into one configuration location.
- Remove unused code, such as the unused save handler and helper methods.
- Add employee and department management screens.
- Improve the user interface design and add screenshots.

## Contributors

| Name | Role |
|---|---|
| **Drex** | WinForms application code (repository owner and primary author) |
| `sensitive` | SQL code |
| `sensitive` | Database schema |
| `sensitive` | ERD (Entity-Relationship Diagram) |
| `sensitive` | Project review (no code) |
| `sensitive` | Project review (no code) |

## License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.

```
Copyright (c) 2026 Drex
```
