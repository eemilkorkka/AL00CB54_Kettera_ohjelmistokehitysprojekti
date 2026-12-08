\# Contract Application (Sopimussovellus)



A Windows desktop application for drafting, reviewing and approving \*\*rental contracts\*\* (vuokrasopimukset) collaboratively. Contracts are assembled from reusable text \*\*blocks\*\* (palikat), reviewed and commented on by internal staff, approved, and finally shared with the external renter.



This project was built as a group assignment for the course \*\*AL00CB54 – Agile Application Development Project\*\* (\*Ketterä ohjelmistokehitysprojekti\*).



> The application UI is in Finnish.



\---



\## Table of contents



\- \[Features](#features)

\- \[User roles](#user-roles)

\- \[Contract workflow](#contract-workflow)

\- \[Tech stack](#tech-stack)

\- \[Project structure](#project-structure)

\- \[Database](#database)

\- \[Getting started](#getting-started)

\- \[Test accounts](#test-accounts)

\- \[Known limitations](#known-limitations)

\- \[Team and course](#team-and-course)



\---



\## Features



\- \*\*Login\*\* with username and password. Passwords are stored as BCrypt hashes, never as plain text.

\- \*\*Contract builder\*\*: create a contract by picking blocks from a library, reordering them (↑ / ↓), editing or removing them, saving a draft and previewing the result.

\- \*\*Block library\*\*: reusable clauses (e.g. "1 § Vuokrakohde", "4 § Vakuus") organised into categories. Blocks can be created, edited and copied into new blocks. A copy keeps a reference to the block it came from.

\- \*\*Category management\*\*: add, rename and delete block categories (the UI shows how many blocks each category holds).

\- \*\*Review invitations\*\*: the contract's creator invites internal users as reviewers and/or approvers.

\- \*\*Commenting\*\*: reviewers and the renter can comment on a contract, optionally on a specific block.

\- \*\*Approval flow\*\*: invited users accept or reject their invitation, and approvers approve or reject the contract.

\- \*\*Renter access\*\*: external users (the renter) only see contracts they have been invited to.

\- \*\*User management\*\*: admins can list users and create new ones, choosing role and internal/external type.



\## User roles



Each user has a \*\*role\*\* and a \*\*type\*\*.



| Role | Description |

|---|---|

| `Admin` | Manages users, block categories and the block library. Admins are always internal. |

| `Member` | Internal staff who create and review contracts. |

| `Stakeholder` | A party with an interest in a contract, such as the renter. |



| Type | Description |

|---|---|

| `Internal` | Organisation staff. Sees all contracts. |

| `External` | Outside party (e.g. the renter). Sees only contracts they were invited to. |



\## Contract workflow



A contract moves through these statuses (`ContractStatus`):



```

Draft  ──►  InReview  ──►  Approved

&#x20;                     └──►  Rejected

```



1\. A contract is created as a \*\*Draft\*\* from library blocks.

2\. The creator invites internal reviewers/approvers, which moves the contract to \*\*InReview\*\*.

3\. Reviewers comment; approvers approve or reject.

4\. Once \*\*all approvers have approved\*\*, the creator may invite the \*\*external renter\*\*. The application blocks this invitation until internal approval is complete.

5\. The renter reviews, comments, and accepts or rejects.



\## Tech stack



| Area | Technology |

|---|---|

| Language / runtime | C# on .NET 8 (`net8.0-windows`) |

| UI | WPF (XAML) |

| Database | MySQL |

| DB access | \[MySqlConnector](https://mysqlconnector.net/) + \[SqlKata](https://sqlkata.com/) query builder |

| Password hashing | \[BCrypt.Net-Next](https://github.com/BcryptNet/bcrypt.net) |

| Modelling | DBML / dbdiagram.io (ER diagram) |



\## Project structure



```

.

├── ContractApplication/          # Visual Studio solution and WPF application

│   ├── Controllers/              # Application logic; return Result / Result<T> to the views

│   ├── Models/                   # Contract, ContractBlock, Block, Category, User, Comment, ...

│   ├── Repositories/             # Data access (SqlKata queries)

│   │   └── Interfaces/           # Repository interfaces

│   ├── Services/                 # Helper services used by views (e.g. CategoryService)

│   ├── Views/                    # WPF windows (XAML + code-behind)

│   ├── Converters/               # WPF value converters

│   ├── Database.cs               # Singleton that builds the MySQL connection

│   ├── Session.cs                # Holds the logged-in user's details

│   └── ContractApplication.slnx

├── tietokanta.sql                # Database schema + demo data (MySQL)

├── ER\_model.dbml                 # Early ER model (DBML)

└── ER\_model.dbdiagram            # Early ER model (dbdiagram.io)

```



The code follows a layered structure: \*\*Views → Controllers → Repositories → Database\*\*. Controllers catch exceptions and return a `Result` object (success flag, optional error message, optional data), so views can show user-friendly error messages.



\### Main views



| View | Purpose |

|---|---|

| `Login` | Sign in |

| `MainWindow` | Contract list, new contract, settings, pending invitations |

| `ContractManagement` | Build/edit a contract from blocks |

| `ContractWindow` | Read a contract and comment on it |

| `ContractReview` | Preview, approve or reject a contract |

| `ContractApprovals` | Approval status, invite the renter |

| `InviteReviewers` | Choose reviewers and approvers |

| `Blocks`, `BlockCreation`, `EditBlock` | Block library |

| `Categories`, `RenameCategory` | Block categories |

| `UserList`, `CreateUser` | User administration |



\## Database



The schema lives in \[`tietokanta.sql`](./tietokanta.sql). Main tables:



| Table | Description |

|---|---|

| `users` | Accounts: name, email, username, BCrypt password hash, role, type |

| `contract` | Contract header: title, creator, status, timestamps |

| `contract\_block\_category` | Categories for blocks |

| `block` | Reusable block templates |

| `contract\_block` | Block instances belonging to one contract, with a `position` for ordering |

| `contract\_invitations` | Who was invited to a contract, and whether they are reviewer, approver or renter, plus invitation and approval status |

| `comment` | Comments on a contract or a specific block |



Blocks are \*\*copied\*\* into a contract (`contract\_block.sourceBlockId` points to the template), so editing a contract's block does not change the template in the library.



> `ER\_model.dbml` / `ER\_model.dbdiagram` are the earlier design drafts. `tietokanta.sql` is the up-to-date schema.



\## Getting started



\### Prerequisites



\- Windows (WPF is Windows-only)

\- \[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

\- MySQL Server (or MariaDB)

\- Visual Studio 2022 or newer with the ".NET desktop development" workload (recommended)



\### 1. Create the database



```bash

mysql -u root -p < tietokanta.sql

```



This \*\*drops and recreates\*\* a database named `sopimus\_db`, creates the tables and inserts demo data.



\### 2. Configure the connection



The application reads its connection settings from environment variables. If a variable is not set, the default is used.



| Variable | Default |

|---|---|

| `SOPIMUS\_DB\_SERVER` | `localhost` |

| `SOPIMUS\_DB\_PORT` | `3306` |

| `SOPIMUS\_DB\_USER` | `root` |

| `SOPIMUS\_DB\_PASSWORD` | \*(empty)\* |



PowerShell example:



```powershell

$env:SOPIMUS\_DB\_USER = "root"

$env:SOPIMUS\_DB\_PASSWORD = "your-password"

```



If you start the app from Visual Studio, set these in the project's launch settings or in your system environment variables.



\### 3. Run



Open `ContractApplication/ContractApplication.slnx` in Visual Studio and press \*\*F5\*\*, or from the command line:



```bash

cd ContractApplication

dotnet run

```



\## Test accounts



The demo data in `tietokanta.sql` creates these users. All use the password \*\*`admin123`\*\*.



| Username | Role | Type |

|---|---|---|

| `test\_admin` | Admin | Internal |

| `maijameikalainen` | Member | Internal |

| `virpi` | Stakeholder | External (renter) |



The demo data also includes sample block categories (residential, commercial, general terms), sample blocks, two contracts and example comments.



> \*\*Security note:\*\* These credentials are for local development and demos only. Do not use them in any real environment.



\## Known limitations



\- `AuthController.Logout()` is not implemented yet.

\- There are no automated tests in the repository.

\- Notifications (e.g. email) are not implemented. Invitations are shown inside the application.



\## Team and course



\- \*\*Course:\*\* AL00CB54 – Agile Application Development Project

\- \*\*Repository:\*\* \[eemilkorkka/AL00CB54\_Kettera\_ohjelmistokehitysprojekti](https://github.com/eemilkorkka/AL00CB54\_Kettera\_ohjelmistokehitysprojekti)



The work was done in an agile way, in iterations, with the project built incrementally from user-facing features.

