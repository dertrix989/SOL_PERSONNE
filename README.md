# SOL_PERSONNE: people management with Azure SQL (WPF)

A CRUD desktop application to manage a list of people (first name, last name) stored in an **Azure SQL** database.

> School project carried out as part of the BTS SIO curriculum. The original repository is hosted on Azure DevOps; this is a public mirror.

## Features
- List, add, edit and delete people, each in its own dialog window
- The list refreshes live after each change (shared coordination object)
- Input validation and error handling: messages for an empty selection or empty fields, `try/catch` around database calls
- Fully asynchronous data access (`async`/`await`)
- Singleton database access class
- Connection status label
- Test data generated with **Bogus**

## Solution structure
| Project | Role |
|---|---|
| `SQL_PERSONNE` | SQL database project (`PERSONNE` table + initialisation) |
| `LIB_BDD_PERSONNES` | Data access with Dapper + `Microsoft.Data.SqlClient` (singleton) |
| `COORDINATION` | Control layer with bindable properties (`NOTIFIABLE`) |
| `IHM_PERSONNES` | WPF user interface (main window + add / edit / delete windows) |
| `TEST_LIB_BDD` | Console test project using Bogus |

## Tech stack
C# / .NET 10 · WPF · Azure SQL Database · Dapper · Bogus

## Getting started
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (17.14+) or later, with the *.NET desktop development* workload (to open the `.slnx` solution)
- An Azure SQL (or SQL Server) database initialised with `SQL_PERSONNE`

> **Note:** the credentials in this public copy have been replaced with `YOUR_PASSWORD`. Before running the app, set your own SQL Server / Azure SQL server name and password in the connection string and in `INITIALISATION.sql`.

```bash
git clone https://github.com/dertrix989/SOL_PERSONNE.git
cd SOL_PERSONNE
dotnet run --project IHM_PERSONNES
```

**Author:** Maoris Fernandez, BTS SIO student (SLAM option, software development), Lycée CCI du Gard, Nîmes, France.
