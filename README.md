# SalesCore: Sales & Inventory Management System

**SalesCore** is a Windows desktop app for clothing stores. It tracks stock by size, color and selling unit, records sales and returns in SQL Server, and prints invoices and receipts through SAP Crystal Reports.

[Getting started](#getting-started) · [Demo accounts](#demo-accounts) · [Quick demo](#quick-demo) · [Final defense flow](docs/FINAL_DEMO_FLOW.md) · [Screenshots](#screenshots) · [Team](#team)

## Demo accounts

Publishing `SalesManager.DB` creates these accounts for demonstration and grading. Change the passwords before using the system outside a demo.

| Role | Username | Password | Access |
| :--- | :--- | :--- | :--- |
| Admin | `admin` | `admin123` | Manage products, inventory and customers; review reports and reverse sales. |
| Manager | `manager` | `manager123` | Review all sales and returns, process refunds, void completed sales and reprint receipts. |
| Cashier | `dongie` or `rhenamae` | `cashier123` | Ring up sales, manage orders and review transactions for their own sales. |

## Quick demo

1. **Admin → Products:** Select a product such as socks and click **Add Variant**. Enter a unique SKU, choose **Pack**, **Pair**, and **6** per pack. Set the price to ₱199 per pack and stock to 10 packs (60 pairs). Save the variant. Inventory lists variants, so a product without a variant will not appear there.
2. **Cashier → POS:** Add the variant, set the quantity to 2 and apply a ₱10 line discount. At 12% VAT, the total is **₱434.56**. Choose Cash, use **Apply Payment** to enter ₱500, then click **Process Sale**. The invoice opens in Crystal Reports. Change is ₱65.44 and stock is 8 packs.
3. **Manager → Sales History:** Select that invoice and click **Return / Refund**. Enter `1` in **Return Qty**, choose the method, give a reason and click **Process Return**. The refund receipt shows **₱217.28** including VAT. Stock is now 9 packs.
4. **Manager → Sales History:** To demonstrate **Void Sale**, use a **different completed demo sale with no previous returns**. Enter a reason and confirm. SalesCore restores all units and marks the invoice **Voided**.

### Printing and reprinting

Use the Crystal viewer toolbar to print or export. Each refund has its own receipt number, so select the specific return when a sale has multiple refunds.

| Document | Where to open it |
| :--- | :--- |
| Sales invoice | **Sales History → Invoice · Crystal**, or the last invoice button in POS |
| Refund or void receipt | **Returns → Receipt · Crystal** |
| Sales summary, inventory stock or movement report | **Reports → Generate → Crystal Report** |

### Package setup

If a variant shows **setup required**, open **Admin → Products → Edit Variant**. Check the physical label, select **Contains** and enter the count in one package. This keeps the existing number of packages in stock. Unconfigured packages are excluded from checkout and new orders until saved. Use a different SKU for a different pack size once stock or transactions exist.

---

## Features

| Area | What it does |
| :--- | :--- |
| **Login and roles** | Admin, Cashier and Manager have separate permissions. Managers open directly in Sales History with access to Returns. |
| **Dashboards** | Admins get an overview of the store. Cashiers get a simple screen for making sales. |
| **Products** | Choose Piece (one garment), Pair (socks or shoes), Set (a complete outfit), Pack or Box per SKU. For packages, enter the actual number of pieces, pairs or sets inside. Prices, stock, reorder thresholds, sales and returns count whole selling units. |
| **Inventory** | Track how many items are in stock. Low-stock alerts warn staff when apparel is running out. |
| **Customers** | Add, edit, search and remove customers. The protected Walk-In Customer stays as the POS default. |
| **Sales** | Cashiers pick a customer, ring up items, choose a payment method (Cash, Card, GCash or Bank Transfer), and pay the total including the configured sales tax (12% VAT by default). Payment amount and change are saved with the sale. |
| **Sales orders** | Create a pending order for a customer, review its items, then complete it into a paid sale or cancel it. Pending orders do not touch stock until they are completed. |
| **Sales history and invoices** | Search every sale by invoice number, customer, cashier or date. Open a printable invoice with line items, discounts, VAT, payment method, amount paid, change and any refunds. |
| **Voids and refunds** | In Sales History, a Manager or Admin can refund selected quantities or void an entire sale that has no prior returns. A void uses the original payment method, restores stock, preserves the invoice and excludes it from sales totals. Both actions require a reason. |
| **Reports** | Print invoices, refund and void receipts, sales summaries and inventory reports from SAP Crystal Reports. The Reports screen also exports CSV. |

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

### Manager

| Sales History | Returns and Refunds |
| :---: | :---: |
| ![Manager actions](docs/screenshots/sales-history-crystal.png) | ![Returns and Refunds](docs/screenshots/sales-returns.png) |

### SAP Crystal Reports

| Sales invoice | Refund receipt |
| :---: | :---: |
| ![Sales invoice](docs/screenshots/sales-invoice.png) | ![Refund receipt](docs/screenshots/crystal-refund.png) |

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
* **Roles are enforced in code.** Admins maintain products and inventory. Managers and Admins can review all invoices and reverse transactions. Cashiers can edit an unpaid cart, finalize POS sales and reprint their own transactions.
* **Sales are all-or-nothing.** If updating the stock fails, the sale is cancelled too.
* **Reports come from stored procedures** in the database.
* **Crystal Reports run in a companion viewer.** Finalizing a sale or processing a reversal opens the saved transaction in `SalesManager.CrystalViewer` (.NET Framework 4.8 x64). Use its toolbar to print or export. To reprint, select **Invoice · Crystal** in Sales History or **Receipt · Crystal** in Returns. The viewer checks the supplied user ID against the database role and original sale owner.
* **Tax is configurable and calculated twice.** The UI shows the tax on the POS summary and receipt, and `sp_ProcessSaleTransaction` recalculates it on the server before saving, so a stale or tampered client total is rejected.
* **Orders, sales, returns and stock move together.** `sp_CreateSalesOrder`, `sp_CompleteSalesOrder`, `sp_ProcessSaleReturn` and `sp_ProcessSaleTransaction` run in transactions. Completing an order or saving a sale reduces stock; a return adds the stock back and records the refund amount and method.
* **Returns cannot exceed what is left.** `sp_ProcessSaleReturn` checks the original sale line, the quantity already returned and the refund total, so the same item cannot be refunded twice.
* **Customer changes are admin-only.** Cashiers can view customers and pick one at the POS, but only Admins can add, edit or delete them.
* **Settings live in a config file.** The database connection strings and `TaxRate` (for example `0.12` for 12% VAT) are in `SalesManager.UI/App.config`, and you can switch profiles without editing the file.
* **Errors are logged** to `SalesManager-Debug.logs` in the app's folder (`bin\Debug\net8.0-windows`).

---

## Team

| IT13 final project |
| :--- |
| Arapoc, Dongie Ana Marie |
| Tuyac, Sophia Khym |
| Nalzaro, Rhena Mae |
| Coronia, Ian Miguel |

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

**Updating an existing installation?** Publish the latest `SalesManager.DB` project to your current database, rebuild the Crystal viewer in Release, then rebuild and restart the UI. Running the seed script alone does not update the schema or stored procedures.

### What you need

* **Visual Studio 2022 or 2026** with the **.NET desktop development** and **Data storage and processing** workloads. The `SalesManager.DB` project needs the second one (it installs SQL Server Data Tools), and `dotnet build` cannot build it.
* **.NET 8 SDK**
* **.NET Framework 4.8 targeting pack** and **SAP Crystal Reports runtime for .NET Framework, 64-bit (SP25)** to build the companion viewer. Install the 64-bit runtime on every PC that previews or prints documents.
* **A SQL Server to hold the database.** Pick one:
  * **LocalDB** is the easiest. It comes with the Data storage and processing workload.
  * **A full SQL Server instance** (Express or Developer edition) also works. See [Using SSMS or SQL Server Express](#using-ssms-or-sql-server-express).

### Steps

1.  **Download the project:**
    ```bash
    git clone https://github.com/darapoc146789tc-akf/SalesCore_C-Project.git
    cd SalesCore_C-Project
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
5.  **Build the Crystal viewer** from the repository root:
    ```powershell
    dotnet build SalesManager.CrystalViewer -c Release
    ```
6.  **Run SalesCore:** Set `SalesManager.UI` as the startup project in Visual Studio and press **F5**. Sign in with a [demo account](#demo-accounts).

If a document does not open, check that `SalesManager.CrystalViewer.exe`, its DLLs and the `Reports` folder are beside `SalesManager.UI.exe`. The UI build copies them from the viewer's Release output. Rebuild the viewer first, then the UI.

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
3. Switch the app to the `SqlExpress` profile, then restart Visual Studio:
   ```powershell
   setx SALESMANAGER_DB_PROFILE SqlExpress
   ```
4. Run the app. Open the same instance in SSMS to watch the data change. To switch back later, run `setx SALESMANAGER_DB_PROFILE LocalDb` and restart Visual Studio.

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

Use the [four-person speaking script](docs/FOUR_PERSON_SCRIPT.md) for the 15-minute defense. It includes each presenter's lines, screen cues, handoffs and practice questions. The [demo flow](docs/FINAL_DEMO_FLOW.md) covers all 22 requirements, the SQL verification query and an eight-minute version. Earlier progress scripts may show older button labels or permissions.

* [docs/PROGRESS_PRESENTATION_SCRIPT.md](docs/PROGRESS_PRESENTATION_SCRIPT.md) — complete 15-minute progress walkthrough: add a product, variant, stock and customer, make a sale, take a return, open the reports and Crystal, with a requirement-by-requirement cheat sheet.
* [docs/PROGRESS_REPORT_WALKTHROUGH.md](docs/PROGRESS_REPORT_WALKTHROUGH.md) — 8-minute progress-report script with exact clicks and printable cheat card.
* [docs/DEMO_CLICK_TRACK.md](docs/DEMO_CLICK_TRACK.md) — pure click-by-click track for the whole demo (no speeches).
* [docs/DEMO_SCRIPT_SIMPLE.md](docs/DEMO_SCRIPT_SIMPLE.md) — longer click-by-click final demo.
* [docs/DEFENSE_ROADMAP.md](docs/DEFENSE_ROADMAP.md) — requirement audit, demo plan, Q&A.
* [docs/REQUIREMENTS_CHECKLIST.md](docs/REQUIREMENTS_CHECKLIST.md) — requirement tick-boxes.
