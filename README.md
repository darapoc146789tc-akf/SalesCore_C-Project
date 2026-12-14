# SalesCore: Sales & Inventory Management System

**SalesCore** is a point-of-sale and inventory system for a clothing store. It is a Windows Forms desktop app built with C# and .NET 8, and it keeps its data in Microsoft SQL Server.

**Development team (IT13 final project):** Arapoc, Dongie Ana Marie; Coronia, Ian Miguel; Nalzaro, Rhena Mae; Tuyac, Sophia Khym

---

## Features

| Area | What it does |
| :--- | :--- |
| **Login and roles** | Users log in as either an Admin or a Cashier, and each role only sees what it needs. |
| **Dashboards** | Admins get an overview of the store. Cashiers get a simple screen for making sales. |
| **Products** | Add, edit and remove products. Search by name, category, SKU or supplier. Comes with 100 sample products. |
| **Inventory** | Track how many items are in stock. Low-stock alerts warn staff when apparel is running out. |
| **Customers** | Add, edit, search and remove customers. The protected Walk-In Customer stays as the POS default. |
| **Sales** | Cashiers pick a customer, ring up items, choose a payment method (Cash, Card, GCash or Bank Transfer), and pay the total including the configured sales tax (12% VAT by default). Payment amount and change are saved with the sale. |
| **Sales orders** | Create a pending order for a customer, review its items, then complete it into a paid sale or cancel it. Pending orders do not touch stock until they are completed. |
| **Sales history and invoices** | Search every sale by invoice number, customer, cashier or date. Open a printable invoice with line items, discounts, VAT, payment method, amount paid, change and any refunds. |
| **Returns and refunds** | Return part or all of a sale, choose the refund method and enter a reason. Returned stock goes back into inventory, and the refund is limited to the quantity and amount that is still returnable. |
| **Reports** | Inventory and sales reports built from the saved data. Sales reports include tax, customer, payment and refund information. Any sale can also be opened as an SAP Crystal Report from the POS screen (right after a sale) or from Sales History (companion viewer in `SalesManager.CrystalViewer`; needs the SAP Crystal runtime on the PC). |

---

## Screenshots

### Login

![Login](docs/screenshots/login.png)

### Admin

| Dashboard | Product Maintenance |
| :---: | :---: |
| ![Admin Dashboard](docs/screenshots/admin-dashboard.png) | ![Product Maintenance](docs/screenshots/product-maintenance.png) |

| Inventory Management | Reports |
| :---: | :---: |
| ![Inventory Management](docs/screenshots/inventory-management.png) | ![Reports](docs/screenshots/reports.png) |

| Customer Management | Add / Edit Customer |
| :---: | :---: |
| ![Customer Management](docs/screenshots/customer-management.png) | ![Customer Details](docs/screenshots/customer-detail.png) |

### Sales Management

| Sales Orders | Sales History |
| :---: | :---: |
| ![Sales Orders](docs/screenshots/sales-orders.png) | ![Sales History](docs/screenshots/sales-history.png) |

| Create Order | Return / Refund |
| :---: | :---: |
| ![Create Sales Order](docs/screenshots/sales-order-form.png) | ![Return and Refund](docs/screenshots/sales-return-form.png) |

| Invoice | Returns and Refunds |
| :---: | :---: |
| ![Sales Invoice](docs/screenshots/sales-invoice.png) | ![Returns and Refunds](docs/screenshots/sales-returns.png) |

| Crystal Report (SAP) | Sales History |
| :---: | :---: |
| ![Crystal Report with cashier, items, discount, VAT, payment and change](docs/screenshots/crystal-sale-report.png) | ![Sales History with Crystal Report button](docs/screenshots/sales-history-crystal.png) |

### Cashier

| Dashboard | Point of Sale |
| :---: | :---: |
| ![Cashier Dashboard](docs/screenshots/cashier-dashboard.png) | ![Point of Sale](docs/screenshots/point-of-sale.png) |

---

## How It Is Built

The code is split into four layers, so each part has one job:

* **UI:** The Windows Forms screens the user sees.
* **Model:** Simple classes that describe the data, such as products, users and sales.
* **Controller:** The business rules. It takes requests from the UI and asks the Repository for data.
* **Repository:** Reads from and writes to the database.

A few things worth knowing:

* **Passwords are hashed** with BCrypt, so they are never stored as plain text.
* **Roles are enforced in the code, not just the screens.** Only Admins can manage products, adjust inventory and see store-wide sales. Only Cashiers can make sales, and they can only see their own. Stock can never go below zero.
* **Sales are all-or-nothing.** If updating the stock fails, the sale is cancelled too.
* **Reports come from stored procedures** in the database.
* **Crystal Reports run in a companion viewer.** SAP Crystal Reports only supports .NET Framework, so the **Crystal Report** buttons on POS and Sales History launch `SalesManager.CrystalViewer` (a small .NET Framework 4.8 x64 app) with the sale ID and your user ID/role; the viewer re-checks ownership (cashiers only open their own sales) and renders `Reports/SalesCore_SalesReport.rpt` with the cashier, customer, line items, discounts, VAT, totals, payment method, amount paid and change. It needs the SAP Crystal runtime (64-bit) installed on the PC; if the viewer files are missing, the button shows a warning and the rest of the app is unaffected.
* **Tax is configurable and calculated twice.** The UI shows the tax on the POS summary and receipt, and `sp_ProcessSaleTransaction` recalculates it on the server before saving, so a stale or tampered client total is rejected.
* **Orders, sales, returns and stock move together.** `sp_CreateSalesOrder`, `sp_CompleteSalesOrder`, `sp_ProcessSaleReturn` and `sp_ProcessSaleTransaction` run in transactions. Completing an order or saving a sale reduces stock; a return adds the stock back and records the refund amount and method.
* **Returns cannot exceed what is left.** `sp_ProcessSaleReturn` checks the original sale line, the quantity already returned and the refund total, so the same item cannot be refunded twice.
* **Customer changes are admin-only.** Cashiers can view customers and pick one at the POS, but only Admins can add, edit or delete them.
* **Settings live in a config file.** The database connection strings and `TaxRate` (for example `0.12` for 12% VAT) are in `SalesManager.UI/App.config`, and you can switch profiles without editing the file.
* **Errors are logged** to `SalesManager-Debug.logs` in the app's folder (`bin\Debug\net8.0-windows`).

---

## Team

This project was designed and built from scratch by the four members below. No other people contributed code or design.

| Name |
| :--- |
| Arapoc, Dongie Ana Marie |
| Coronia, Ian Miguel |
| Nalzaro, Rhena Mae |
| Tuyac, Sophia Khym |

---

## Tech Stack

* C# (.NET 8, Windows Forms)
* Microsoft SQL Server
* Git and GitHub
* Visual Studio and SQL Server Management Studio (SSMS)
* `Microsoft.Data.SqlClient` for database access and `BCrypt.Net-Next` for password hashing
* SAP Crystal Reports for Visual Studio (SP25 runtime), used by the .NET Framework companion viewer

---

## Getting Started

### What you need

* **Visual Studio 2022 or 2026** with the **.NET desktop development** and **Data storage and processing** workloads. The `SalesManager.DB` project needs the second one (it installs SQL Server Data Tools), and `dotnet build` cannot build it.
* **.NET 8 SDK**
* **(Optional, only for the Crystal Report feature) SAP Crystal Reports runtime for .NET Framework, 64-bit (SP25).** The main app builds and runs without it. Building `SalesManager.CrystalViewer` requires it, because that project references the runtime's assemblies from the GAC; at runtime the viewer exe, its DLLs and its `Reports` folder must sit next to `SalesManager.UI.exe` (the packaging script copies them into the zip, and the UI build copies an existing viewer build next to the app automatically, so **F5 works too**).
* **A SQL Server to hold the database.** Pick one:
  * **LocalDB** is the easiest. It comes with the Data storage and processing workload.
  * **A full SQL Server instance** (Express or Developer edition) also works. See [Using SSMS or SQL Server Express](#using-ssms-or-sql-server-express).

### Steps

1.  **Download the project:**
    ```bash
    git clone https://github.com/darapoc146789tc-akf/SalesCore_C-Project.git
    ```
2.  **Open the solution:** Open `SalesManager.sln` in Visual Studio.
3.  **Create the database:**
    * Right-click the `SalesManager.DB` project and choose **Publish**.
    * Set the target server to `(localdb)\MSSQLLocalDB` (or your own SQL Server) and the database name to **`SalesManager.DB`**. The app expects this exact name.
    * Click **Publish**. This creates the tables and adds the starting data: users, categories, suppliers, a walk-in customer and 100 sample products.
    * Publishing again is safe. Existing data is not duplicated.
4.  **Choose a database profile.** `SalesManager.UI/App.config` has two ready-made connection strings, called profiles:
    * `LocalDb` uses `(localdb)\MSSQLLocalDB`. This is the default.
    * `SqlExpress` uses `.\SQLEXPRESS`.

    To switch, see [Using SSMS or SQL Server Express](#using-ssms-or-sql-server-express).
5.  **Run the app:** Set `SalesManager.UI` as the startup project and press F5.

### Creating the database from the command line

The **Publish** step above can also be done with two commands, which is handy for scripts and for setting up a fresh machine. Run them from the repository root in PowerShell.

**1. Build the database project into a `.dacpac`:**

```powershell
$msbuild = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" `
    -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' |
    Select-Object -First 1
& $msbuild SalesManager.DB\SalesManager.DB.sqlproj /p:Configuration=Release
```

**2. Publish it (creates the database, tables, stored procedures and seed data):**

```powershell
$sqlpackage = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" `
    -latest -find '**\SqlPackage.exe' |
    Select-Object -First 1
& $sqlpackage /Action:Publish `
    /SourceFile:SalesManager.DB\bin\Release\SalesManager.DB.dacpac `
    /TargetConnectionString:"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SalesManager.DB;Integrated Security=True"
```

Change the `Data Source` in the last command to `.\SQLEXPRESS` (and add `TrustServerCertificate=True`) to publish to SQL Server Express instead of LocalDB. Keep the database name `SalesManager.DB`.

Publishing is safe to run again: the schema is updated in place and the seed script (`SalesManager.DB/Scripts/PostDeployment.sql`) only inserts data that is missing, so nothing is duplicated. The seed adds the demo users, 3 categories, 5 suppliers, a walk-in customer, and 100 products with 5 variants each.

To run the seed script by itself (for example after deploying the schema some other way):

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d SalesManager.DB -i SalesManager.DB\Scripts\PostDeployment.sql
```

### Using SSMS or SQL Server Express

SSMS is a tool for looking at a database. To browse the LocalDB database, connect to server `(localdb)\MSSQLLocalDB` with Windows Authentication and expand **Databases** to find `SalesManager.DB`.

To use SQL Server Express instead of LocalDB:

1. Install SQL Server Express (or Developer) and SSMS, and check that you can connect to it in SSMS (for example `.\SQLEXPRESS`).
2. Publish `SalesManager.DB` to that instance (step 3 above). Keep the database name `SalesManager.DB`.
3. Switch the app to the `SqlExpress` profile, then restart Visual Studio (it only reads environment variables when it starts):
   ```powershell
   setx SALESMANAGER_DB_PROFILE SqlExpress     # use SQL Server Express
   setx SALESMANAGER_DB_PROFILE LocalDb        # go back to LocalDB
   ```
4. Run the app. Open the same instance in SSMS to watch the data change.

Good to know:

* The app picks its database in this order: the `SALESMANAGER_CONNECTION_STRING` environment variable (a full connection string), then `SALESMANAGER_DB_PROFILE` (`LocalDb` or `SqlExpress`), then `DatabaseProfile` in `SalesManager.UI/App.config` (`LocalDb` by default). A blank value counts as not set, and an unknown profile name shows an error that lists the valid ones.
* If your instance is not called `SQLEXPRESS`, edit the `SqlExpress` entry in `App.config`. For a SQL login instead of Windows, replace `Integrated Security=True` with `User ID=yourname;Password=yourpassword`. Keep `TrustServerCertificate=True` for a local server, or you may get a certificate error.
* Each server has its own copy of `SalesManager.DB`, so publish the database to a server before switching to it.

### Building the .exe

See [docs/BUILDING.md](docs/BUILDING.md) to build `SalesManager.UI.exe` and a zip you can share.

### Running the tests

```bash
dotnet test SalesManager.Controller.Tests
```

Most tests do not need a database. The database tests build a temporary copy of the database on the server you have selected (LocalDB by default) and delete it afterwards, so your real `SalesManager.DB` data is never touched. If that server cannot be reached, those tests are skipped instead of failing.

The same tests run automatically on GitHub for every push and pull request (see `.github/workflows/ci.yml`).

### Presentation docs

* [docs/PROGRESS_PRESENTATION_SCRIPT.md](docs/PROGRESS_PRESENTATION_SCRIPT.md) — complete 15-minute progress walkthrough: add a product, variant, stock and customer, make a sale, take a return, open the reports and Crystal, with a requirement-by-requirement cheat sheet.
* [docs/PROGRESS_REPORT_WALKTHROUGH.md](docs/PROGRESS_REPORT_WALKTHROUGH.md) — 8-minute progress-report script with exact clicks and printable cheat card.
* [docs/DEMO_CLICK_TRACK.md](docs/DEMO_CLICK_TRACK.md) — pure click-by-click track for the whole demo (no speeches).
* [docs/DEMO_SCRIPT_SIMPLE.md](docs/DEMO_SCRIPT_SIMPLE.md) — longer click-by-click final demo.
* [docs/DEFENSE_ROADMAP.md](docs/DEFENSE_ROADMAP.md) — requirement audit, demo plan, Q&A.
* [docs/REQUIREMENTS_CHECKLIST.md](docs/REQUIREMENTS_CHECKLIST.md) — requirement tick-boxes.

---

## Default Logins (Demo Only)

> **Warning:** These accounts are created for demonstration and grading only. Their passwords are public in this README. Never use them in a real deployment. Delete them or change their passwords first.

| Role | Username | Password |
| :--- | :--- | :--- |
| **Admin** | `admin` | `admin123` |
| **Cashier** | `dongie` | `cashier123` |
| **Cashier** | `rhenamae` | `cashier123` |
