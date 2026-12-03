## DVLD – Driving & Vehicle License Department System

A Windows desktop application for managing a driving and vehicle license department: people, users, driving license applications, tests, license issuing, renewals, replacements, detentions, and international licenses.

Built as a learning project following Dr. Mohammed Abu-Hadhoud's C# course (ProgrammingAdvices, Course 19), then extended with my own improvements (see below).

## Tech Stack

- C# / .NET Framework (Windows Forms)
- SQL Server (ADO.NET, parameterized queries)
- 3-layer architecture

## Architecture

```
DVLD               → Presentation layer (WinForms UI, global helpers)
DVLD_Buisness      → Business layer (rules and entities)
DVLD_DataAccess    → Data access layer (SQL queries)
```

Each layer only depends on the one below it: `DVLD` → `DVLD_Buisness` → `DVLD_DataAccess`.

## Main Features

- Manage people (add, update, search, filter)
- Manage users, login, and change password
- Local driving license applications
- Driving tests: vision, written, and street, with appointments
- Issue, renew, replace, detain, and release licenses
- International driving licenses
- Driver records

## My Additions

- **Remember Me with the Windows Registry**: login credentials are stored in `HKEY_CURRENT_USER` instead of a text file.
- **Password hashing (SHA-256)**: passwords are hashed before they are saved to the database, and the login and change password flows compare hashes.
- **Event Log logging**: exceptions are written to the Windows Event Log (source: `DVLD`) through a single helper class instead of being silently swallowed.

## Getting Started

### Requirements

- Windows
- Visual Studio 2019 or later
- SQL Server (local instance)

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/WasanAljuhani/DVLD.git
   ```
2. Create a SQL Server database named `DVLD` and create the tables the project expects.
   *(Add your database creation script here if you decide to include one.)*
3. Check the connection string in `DVLD_DataAccess/clsDataAccessSettings.cs`:
   ```csharp
   Server=.;Database=DVLD;Integrated Security=True
   ```
4. Open `DVLD/DVLD.sln` in Visual Studio and run the project.

> **Note:** The first run needs Visual Studio (or the app) to run as Administrator so the `DVLD` Event Log source can be created. After that it works normally.

## Notes

- Passwords are hashed with plain SHA-256 for learning purposes. A production system should use a salted, slow algorithm such as PBKDF2 or bcrypt.
- "Remember Me" stores the original password in the user's Registry hive, which is acceptable for a learning project only.

## Author

**Wasan Aljuhani**
Computer Science student, focusing on backend development with C# and .NET.

