# SalesCore Defense Roadmap, Live Demo Script & Code Walkthrough

Prepared for the IT13 Final Project defense (Sales Management System).
Everything below was mapped to the actual code in this repository
(projects: `SalesManager.UI`, `.Controller`, `.Repository`, `.Model`,
`.Util`, `.DB`).

## Demo accounts (seeded in `SalesManager.DB/Scripts/PostDeployment.sql`)

| Username | Password | Role | Lands on |
|---|---|---|---|
| `admin` | `admin123` | Admin | AdminNavigationForm (Dashboard, Products, Inventory, Customers, Sales Orders, Sales History, Returns, Reports) |
| `dongie` | `cashier123` | Cashier | CashierNavigationForm (Dashboard, POS, Product Listing, Sales Orders, Sales History, Returns, Reports) |
| `rhenamae` | `cashier123` | Cashier | Cashier shell |

## Pre-demo checklist (do this before you enter the room)

1. Build **Release** in Visual Studio and start with F5 (or run the Release exe).
   Do **not** build the whole solution with `dotnet build` on the CLI — the SSDT
   database project (`SalesManager.DB.sqlproj`) only builds inside VS.
2. SQL Server LocalDB must be running and database **`SalesManager.DB`** must
   exist (seeded: 100 products / 500 variants, 3 users, Walk-In customer).
3. **Log in promptly.** The login screen has a 5-minute inactivity timer
   (`LoginForm` `inactivityTimer`, 300000 ms) that closes the app. Walk in,
   launch, log in.
4. Rehearse the exact script below once on the demo machine. The peso amounts
   stay the same every run (same product/quantity/discount); only the invoice
   number changes — read the new Sale ID out loud when it appears.
5. Close VS notifications / popups. Printer is **not** needed: receipt/invoice
   use Print Preview.

## 1. Requirement-to-Code Audit Table

Status key: ✅ implemented · ⚠️ partial / differs from literal wording · ❌ missing in UI.

### 1A. General requirements

| Requirement | Status | Form / UserControl (`SalesManager.UI`) | Controller / Repository / Util | SQL (MSSQL) |
|---|---|---|---|---|
| C# WinForms architecture | ✅ | `Forms/*` = dialog screens; `UserControls/*` = switchable screens; two shell forms `AdminNavigationForm.cs`, `CashierNavigationForm.cs`; entry `Program.cs` (`Application.Run(new LoginForm())`, en-PH culture) | Layered: UI → `SalesManager.Controller` (business rules/validation/roles) → `SalesManager.Repository` (ADO.NET data access) → `SalesManager.Model` (POCOs) → `SalesManager.Util` | — |
| Database integration (MSSQL) | ✅ | — | `Util/ConfigurationUtil.cs` picks the connection string: env `SALESMANAGER_CONNECTION_STRING` → env `SALESMANAGER_DB_PROFILE` → App.config `DatabaseProfile` setting (LocalDB default `Server=(localdb)\MSSQLLocalDB;Database=SalesManager.DB`) | All data access via stored procedures + table-valued parameters (`CommandType.StoredProcedure`, `SqlParameter`). DB project: `SalesManager.DB` (SSDT) |
| Parameterized queries / SQL-injection safety | ✅ | — | Every repository uses `Parameters.AddWithValue("@Name", value)`; **no SQL string concatenation** (e.g. `SalesRepository.cs` sale insert, `UserRepository.cs:57` login lookup, `SalesHistoryRepository.cs`) | Stored procedures only; text parameters are values, never code |
| Database design / relationships | ✅ | — | — | 12 tables in `SalesManager.DB/Tables`: `Categories, Suppliers, Products, ProductVariants, Customers, Users, Sales, SalesItems, SalesOrders, SalesOrderItems, SalesReturns, SalesReturnItems, Inventory`. PKs = `IDENTITY`everywhere; FKs e.g. `Products→Categories/Suppliers`, `ProductVariants→Products`, `Sales→Customers/Users`, `SalesItems→Sales/ProductVariants`, `SalesOrders→Customers/Users/Sales`, all return tables chained; `CHECK` constraints (roles, payment methods, `StockQuantity>=0`, amounts `>=0`, tax rate 0–1); unique indexes on `Customers.Phone/Email`, `ProductVariants.SKU`, `Users.Username` |
| Login & authentication | ✅ | `Forms/LoginForm.cs` (`btnLogin_Click`) — empty-field warnings, show-password toggle, 5-attempt lockout (`MAX_ATTEMPTS`) that closes the app, 5-min inactivity timeout | `UserController.AuthenticateAsync` → `UserRepository.GetByUsernameAsync`; `Util/SecurityUtil.cs` **BCrypt, work factor 12**; unified “Invalid username or password.” (no user enumeration); `Util/SessionUtil.cs` singleton session with `RequireLogin()` / `RequireRole("Admin")` | `Users` table (`HashedPassword` stores `$2a$12$…` hashes, never plaintext) |
| Role-based access | ✅ | Role decides shell: Admin → `AdminNavigationForm`, Cashier → `CashierNavigationForm` (cashier shell has no Inventory/Customers/Product-Maintenance screens; cashier Products is a view-only listing, and cashier Reports is limited to their own sales summary) | Controllers call `SessionUtil.Instance.RequireRole(...)`; cashiers are filtered to their own sales/orders/returns (`SalesHistoryController`, `SalesOrderController`) | `Users.Role` CHECK `IN ('Admin','Cashier')` |
| Dashboard / KPIs | ⚠️ Partial: KPIs + grids, **no chart controls** | `UserControls/AdminDashboardControls.cs`, `CashierDashboardControls.cs` — cards: Today’s Sales, transaction count, Total Products, categories, Low Stock Alerts, out-of-stock count; Recent Stock Alerts + Recent Transactions grids; low-stock rows color-painted (`RowPrePaint`); auto-refresh timer | `RefreshDashboardMetrics()` runs 8 queries in parallel (`Task.WhenAll`): `SalesController.GetTotalSalesAsync/GetTransactionCountAsync/GetRecentSalesAsync`, `ProductController.GetTotalCountAsync/GetStockAlertsAsync`, `CategoryController`, `InventoryController.GetLowStockCount/GetOutOfStockCount` | `sp_GetSaleReportsKPIs`, `sp_GetRecentTransactions`, `sp_GetRecentStockAlerts`, inventory KPI procs |
| CRUD — Products & Variants | ✅ | `ProductMaintenanceControls.cs` + `Forms/ProductDetailForm.cs`, `ProductVariantDetailForm.cs`; `ProductListingControls.cs` (read-only listing for cashiers) | `ProductController` (validates SKU/name/prices ≥ 0, reorder ≥ 0, stock ≥ 0) → `ProductRepository` | `sp_AddProduct, sp_EditProduct, sp_DeleteProduct, sp_AddProductVariant, sp_EditProductVariant, sp_DeleteProductVariant, sp_GetProducts, sp_GetProductByID, sp_GetProductListing…` |
| CRUD — Customers | ✅ | `CustomerManagementControls.cs` + `Forms/CustomerDetailForm.cs`; also selectable in POS combo | `CustomerController` (name required/length, phone charset, email format, duplicate phone/email handling), Walk-In customer is protected from edit/delete | `Customers` table (+ unique filtered indexes on Phone/Email) |
| CRUD — Categories / Suppliers | ✅ (via product forms) | Category/Supplier fields inside `ProductDetailForm` | `CategoryController`, `SupplierController` | `Categories`, `Suppliers` tables |
| CRUD — Users | ❌ **No user-management UI** | — | `UserController` has only `AuthenticateAsync` + `GetAllCashierAsync` (Admin-only) | Users are seeded by `PostDeployment.sql` (admin + 2 cashiers, BCrypt hashes). Be honest if asked: “users are provisioned by the DBA script, not a screen.” |
| Data validation | ✅ (3 layers) | UI: `decimal.TryParse/int.TryParse` + friendly `MessageBox` in POS/order/return handlers (e.g. discount ≥ 0, quantity > 0, payment > 0) | Controller layer throws `InvalidOperationException` with plain-English messages (customer fields, product prices/stock, order/return rules, stock caps in cart) | DB layer: `CHECK` constraints + `RAISERROR` guards inside procs (qty > 0, no duplicate lines, tax rate 0–1, valid payment/refund method) |
| Search & filtering | ✅ (dropdown filters apply instantly; text search applies on Search click) | POS: search box + filter combo (`Name`/`Category`) + Search button (`btnSearch_Click`); Sales History: `From/To` date pickers + search text (invoice/customer); Products/Inventory/Customers/Orders screens each have search + filters; Sales History adds an instant **Status** dropdown (All/Completed/Partially Refunded/Refunded), Returns an instant **Method** dropdown (Cash/Card/GCash/Bank Transfer), Sales Orders' status filter is instant too, Inventory filter covers Name/SKU/Category/Supplier, and the New Order product combo filters as you type (autocomplete) | `SalesController.SearchAvailableProductsAsync`, `SalesHistoryController.GetHistoryAsync(start,end,term)`, `ProductController.Search…` etc. Cashier results auto-filtered to own records | `sp_SearchSaleableProducts`, `sp_GetSalesHistory` (date range + `LIKE` on invoice/customer + `ProcessedByUserID`), `sp_SearchProducts`, `sp_SearchInventory`… |
| Navigation | ✅ (panel switching, not classic MDI) | Shell forms host one content panel; sidebar buttons call `LoadScreen(new XxxControls())` which disposes the old control and docks the new one (`AdminNavigationForm.cs:55`); detail/input screens are modal `ShowDialog()` forms (`SalesOrderForm`, `SalesPaymentForm`, `SalesReturnForm`, `PointOfSaleInputForm`, invoice form) | — | — |
| Functional (atomic) transactions | ✅ | POS Finalize / Complete Order / Process Return buttons | `SalesController.FinalizeSaleAsync`, `SalesOrderController.CompleteOrderAsync`, `SalesHistoryController.ProcessReturnAsync` → repositories send a **table-valued parameter** so the whole cart moves in one proc call | `sp_ProcessSaleTransaction`, `sp_CompleteSalesOrder`, `sp_ProcessSaleReturn`: `BEGIN TRANSACTION` + `TRY/CATCH … ROLLBACK … THROW`, `XACT_ABORT ON`; stock removed by one atomic `UPDATE…OUTPUT … WHERE StockQuantity>=qty`; writes `Sales`+`SalesItems`+`Inventory` ledger together |
| Reports / summaries | ✅ print + export (Crystal: see below) | `ReportsManagementControls.cs` (Sales Summary / Inventory Stock / Inventory Movement; period incl. Custom dates; cashier filter for Admin) — `btnGenerate_Click`, Print Preview (`reportDocument_PrintPage`), **Export Spreadsheet = CSV file** (`ExportToCsvAsync` + `SaveFileDialog`) | `SalesController`/`InventoryController` report methods | `sp_GenerateSalesReport`, `sp_GenerateInventoryStockReport`, `sp_GenerateInventoryMovementReport` + KPI procs |
| SAP Crystal Report | ✅ **Merged into `master`** (verified live) | Adds a **Crystal Report** button on POS (last finalized sale) and in `SalesHistoryControls` → launches sidecar exe (verified live from the presenting build) | Sidecar (net48 x64) `SalesManager.CrystalViewer`: `Program.cs` (args `--sale-id/--user-id/--role`), `SaleReportData.cs` (`sp_GetSaleDetails` + ownership re-check), `ReportForm.cs` (`CrystalReportViewer` + `Reports/SalesCore_SalesReport.rpt`). Report shows cashier, customer, items (unit price/discount), subtotal, VAT, total, payment, paid, change, refund | Uses same `sp_GetSaleDetails`. **Prerequisite:** SAP Crystal runtime SP25 (x64) installed on the PC |
| Error handling | ✅ | Every button handler is `try/catch` → friendly `MessageBox` (Warning for business rules, Error for unexpected); app never shows raw stack traces | `Util/LoggerUtil.cs` singleton appends timestamped INFO/WARN/ERROR/FATAL + full exception/stack to `SalesManager-Debug.logs` beside the exe (semaphore-guarded async writes); business exceptions carry user-ready messages from controllers/procs | Proc `RAISERROR` messages are surfaced verbatim as the friendly text |
| User-friendly UI | ✅ | Consistent blue sidebar shell, placeholder hints on login, peso `C2` formatting (en-PH culture in `Program.cs`), confirm dialogs (remove item / finalize / cancel order), disabled-button guards, double-click row to open invoice | — | — |

### 1B. Sales Management scope

| Scope item | Status | Where it lives (Form → Controller → SQL) |
|---|---|---|
| Point of Sale | ✅ | `PointOfSalesControls.cs` (customer combo with Walk-In first, product search by Name/Category, cart grid, qty/discount/payment via modal `PointOfSaleInputForm`, payment-method combo Cash/Card/GCash/Bank Transfer, live subtotal/VAT/total/change labels) → `SalesController` cart logic → `sp_ProcessSaleTransaction` |
| Sales orders | ✅ | `SalesOrdersControls.cs` + `Forms/SalesOrderForm.cs` (create Pending order), Complete via `SalesPaymentForm` → `sp_CompleteSalesOrder` (turns order into a real `Sales` row), Cancel → `sp_CancelSalesOrder`. Only Pending can complete/cancel; cashiers only own orders |
| Invoices & receipts | ✅ | POS receipt: `PointOfSalesControls.saleReceiptDocument_PrintPage` (thermal-style, dynamic paper height, prints discount + VAT lines). Invoice: `Forms/SalesInvoiceForm.cs` from `SalesHistoryControls.ViewSelectedInvoice` — printed via `PrintDocument`/`PrintPreviewDialog`, **multi-page** (`HasMorePages` per item, header repeats) |
| Customer transactions | ✅ | Customers CRUD (`CustomerManagementControls`/`CustomerDetailForm`) + every sale/order/return stores `CustomerID`; a customer’s activity is shown/filterable in Sales History (search by customer name) and POS defaults to the protected Walk-In customer (`CustomerID 1`) |
| Discounts & taxes | ✅ | Per-line discount in cart/order (never negative; capped at line gross **in the proc**); VAT rate from App.config `TaxRate`, default **12%** (`ConfigurationUtil.GetTaxRate()`); server recomputes: `Line = qty×price − discount`, `Subtotal = Σ lines`, `Tax = ROUND(Subtotal×rate,2)`, `Total = Subtotal + Tax` |
| Sales returns | ✅ | `Forms/SalesReturnForm.cs` (editable return qty per line, live refund preview) → `SalesHistoryController.ProcessReturnAsync` → `sp_ProcessSaleReturn` |
| Refunds | ✅ | Same flow: refund = pro-rata share of line subtotal + tax at the **original** sale rate; written to `SalesReturns`/`SalesReturnItems`, stock restored, `Inventory` ledger `+qty` entry; History shows Refunded amount, Net, and status (Partially/Refunded) |
| Sales history & reports | ✅ | `SalesHistoryControls.cs` (date range + search + Status filter, refunded total banner, View Invoice, Return/Refund) and `ReportsManagementControls.cs` (3 report types, print preview + CSV export) |

**Honest gaps to admit before the panel finds them:** (1) no chart controls on the
dashboard — KPIs are cards + grids; (2) no Users screen — users are seeded;
(3) Crystal Reports runs as a .NET Framework sidecar (merged into `master`); it
needs the SAP SP25 x64 runtime + the viewer files beside the exe — without them
the button just shows a warning and everything else works; (4) LoyaltyPoints column/validation
exists but points accrual per sale is not implemented.

## 2. Live Demo Script (10–12 minutes)

Verified demo data on the seeded database: **All-Weather Parka – P16, XS / Purple,
₱25.39, stock 57** and **Slim Fit Stretch Denim – P17, S / Purple, ₱36.17, stock 50**.
Amounts below are computed for those inputs with the default 12% VAT. If a stock
number differs slightly on stage, the peso totals are unaffected.

| Time | Say / do | Exact clicks & inputs |
|---|---|---|
| 0:00–1:00 **Login (Cashier)** | “First, authentication and role routing.” | Launch app → username `dongie`, password `cashier123` → **LOGIN**. Point out: failed attempts are counted (5 = lockout), passwords are BCrypt-verified, and a cashier lands on the cashier shell (note: no Products/Customers/Inventory menu). |
| 1:00–4:00 **POS sale with discount + tax** | “POS: customer, search, cart, discount, payment, finalize.” | Sidebar **Point of Sale** → Customer combo: select **Jose Rizal** → search box type `All-Weather Parka`, filter `Name`, **Search** → click the **XS / Purple ₱25.39** row → **Add Item** twice (qty 2; ₱50.78). Select the cart row → **Apply Discount** → enter `5.00` → Save (labels now: Subtotal ₱45.78, VAT 12% ₱5.49, Total **₱51.27**). Payment method **Cash** → **Apply Payment** → `100.00` → Save (Change ₱48.73). **Process Sale** → **Yes**. Read out the new **Sale ID**. “Would you like to print a receipt?” → **Yes** → Print Preview shows the SALESCORE receipt (lines, discount, VAT, payment, change) → **Close** the preview. |
| 4:00–6:00 **Sales order lifecycle** | “Orders are reservations; completing one creates the actual sale.” | Sidebar **Sales Orders** → **New Order** → customer **Ana Reyes** → search `Slim Fit`, add **S / Purple ₱36.17 ×1** → **Save Order** (status **Pending** in the list). Select it → **Complete Order** → payment `100.00`, method Cash → confirm. It leaves Pending (Completed) and becomes a sale/invoice. (Cancel works the same way on Pending orders — mention, don’t spend time.) |
| 6:00–7:30 **Sales History + Invoice** | “Everything is auditable by invoice number.” | Sidebar **Sales History** → keep today’s range, search `Jose Rizal` → **Search**: your POS sale shows Completed, ₱51.27. Select it → **View Invoice** → invoice form → **Print Preview** (multi-page safe) → Close. |
| 7:30–9:00 **Return & refund** | “Returns are capped and restock automatically.” | In Sales History select the same sale → **Return / Refund** → set Parka return quantity to `1` (edit the cell), Refund Method **Cash**, Reason `Damaged item` → **Process Return**. Success dialog shows **Refund ₱25.64** (₱22.89 net + ₱2.75 VAT). Back in History (Refresh): status **Partially Refunded**, Refunded ₱25.64, Net reduced. Quick proof: open **Product Listing**, search Parka — stock went 57 → 56 (2 sold − 1 returned). |
| 9:00–10:00 **Dashboard + Reports** | “Numbers roll up everywhere instantly.” | **Dashboard**: Today’s Sales / transaction count now include both new sales. **Reports**: Sales Summary, period Today → **Generate** → KPIs + grid → **Print Report** → Close → **Export Spreadsheet** → save the CSV to Desktop → open it briefly in Excel/Notepad to show real rows. |
| 10:00–11:00 **Admin-only proof + validation** | “Same app, stricter shell and guards.” | **Logout** (sidebar) → login `admin` / `admin123` → **Customers**: select **Walk-In** → try Delete → blocked (“protected system record”). **Products**: open Add/Edit product → clear the name → Save → validation message, nothing written. **Inventory**: open a stock adjustment → try quantity `0`/negative → blocked. (30 seconds each — these prove validation + protection.) |
| 11:00–12:00 **Close + Crystal bridge** | “Reports requirement: printing, CSV — and Crystal Reports.” | Show Reports screen once more. Say: *“For the SAP Crystal Report item: Crystal only runs on .NET Framework while this app is .NET 8, so Sales History's **Crystal Report** button launches a small .NET Framework companion viewer (`SalesManager.CrystalViewer`) with the selected sale — same data through `sp_GetSaleDetails` into our branded `.rpt`. Watch it render in SAP Crystal Reports.”* Click **Crystal Report** on the selected sale and show the rendered report (this PC has the SAP SP25 runtime installed). If asked, show the sidecar project in VS (see Q7). End with architecture one-liner. |

**If something hiccups:** payment-too-small and >stock quantity are *safe* failures —
the app shows a warning and writes nothing (that’s a feature; demo it proudly).
The only true dependency is LocalDB + `SalesManager.DB`; rehearse on the same
machine you’ll present from.

## 3. Code Walkthrough Cheat Sheet (per module)

Architecture in one sentence: **Forms/UserControls (UI) → Controllers (rules) →
Repositories (ADO.NET + stored procedures) → MSSQL**, with `Model` POCOs between
layers and `Util` (Session, Security, Config, Logger) at the side.

### Startup & login
- `Program.Main` sets **en-PH culture** (so `₱` and `C2` formatting are correct), calls `ApplicationConfiguration.Initialize()`, runs `LoginForm`.
- `LoginForm.btnLogin_Click` (Forms/LoginForm.cs:85): trims **username only** (password is hashed as-typed), checks empty fields → `UserController.AuthenticateAsync`.
- `UserController` looks the user up, `SecurityUtil.VerifyPassword` runs **BCrypt.Verify** against the stored `$2a$12$…` hash (work factor 12 = 2¹² rounds, per-password salt). Wrong user *or* wrong password → same `InvalidCredentialsException` (no username probing). 5 fails → `Application.Exit()`.
- Success → `SessionUtil.Instance.SetLoggedInUser(user)` (thread-safe singleton), then role picks the shell and it opens **modally** (`ShowDialog`); logout returns `DialogResult.OK`, login form reappears.

### Navigation shell (Admin/CashierNavigationForm)
- `LoadScreen(UserControl)` (AdminNavigationForm.cs:55): removes + **disposes** the current screen, docks the new one `Fill`. Screens are UserControls, created fresh per click (`new PointOfSalesControls()` etc.), so data reloads every visit. Detail screens (`SalesOrderForm`, `SalesReturnForm`, `ProductDetailForm`, `PointOfSaleInputForm`…) are modal `ShowDialog()` dialogs — that is our “panel switching + modal” answer instead of MDI.
- Sidebar buttons just call `LoadScreen(...)`; Logout button → `SessionUtil.Logout()` + `DialogResult.OK` + Close. Dashboard stops its timer when detached (`OnParentChanged`) and stops querying after logout.

### POS (PointOfSalesControls.cs)
- `POSControls_Load` → `LoadCustomers()` (Walk-In always first in the combo) + `LoadAvailableProducts()` (`sp_GetSaleableProducts` via `SalesController`).
- **Search** (`btnSearch_Click:640`): term + filter (`Name`/`Category`) → `SearchAvailableProductsAsync` → grid rebind. (Say “filtered search”, don’t claim per-keystroke.)
- **Add Item** (`btnAddItem_Click:127`) → `SalesController.AddItemToCart` checks cart qty vs. stock first (“Only X remaining”). Prices shown are display only.
- **Discount/Qty/Payment** buttons open the reusable modal `PointOfSaleInputForm`, `TryParse` the text, reject negatives/zero, then update the cart via the controller. `RefreshCart()` recomputes the labels: Subtotal, Discount, VAT (`TaxRate` from config, default 12%), Grand Total, Change.
- **Finalize** (`btnFinalizeSale_Click:379`): guards empty cart & payment < total → confirm Yes/No → `FinalizeSaleAsync` → success message with Sale ID → optional receipt Print Preview (`saleReceiptDocument_PrintPage`, paper height grows with item count) → cart resets, products reload (stock now lower).
- Under the hood `SalesRepository` packs the cart into a **table-valued parameter** (`udt_SaleItemType`) and calls `sp_ProcessSaleTransaction` — price/tax/stock are **recomputed in SQL from `ProductVariants`**, so a tampered client price is ignored and a stale total is rejected.

### Sales orders (SalesOrdersControls + SalesOrderForm.cs)
- Create: customer + lines (qty ≥ 1, discount ≥ 0, no duplicate variant — checked in `SalesOrderController` and again in `sp_CreateSalesOrder`) → **Pending**. TVP type `udt_SalesOrderItemType`.
- Complete: select Pending order → `SalesPaymentForm` (amount + method) → `sp_CompleteSalesOrder` validates Pending + ownership, consumes stock atomically, inserts the real `Sales`/`SalesItems` (+ Inventory ledger), marks order Completed with `SaleID` link.
- Cancel: Pending only → `sp_CancelSalesOrder`. Cashiers only ever see/work on their own orders (`UnauthorizedAccessException` otherwise).

### Sales History & Invoice (SalesHistoryControls.cs)
- `LoadHistory()` → `GetHistoryAsync(from, to, term)` → `sp_GetSalesHistory` (date range + invoice/customer search; for cashiers the repo always adds their `UserID`, so they physically cannot query others’ sales). Header banner shows total refunded today-ish range.
- Row select → **View Invoice** (`ViewSelectedInvoice:129`) → `GetSaleDetailsAsync` (`sp_GetSaleDetails` returns header + items) → `SalesInvoiceForm` draws the invoice; `PrintPage` paginates with `HasMorePages` so long invoices don’t clip (header repeats each page).
- Double-clicking a row opens the same invoice.

### Returns & refunds (SalesReturnForm.cs → sp_ProcessSaleReturn)
- Form loads the sale’s lines with already-returned quantities; you edit return qty per line; live preview recomputes the refund.
- `btnProcessReturn_Click:200` requires refund method + non-empty reason (≤200 chars).
- Proc caps every line at **sold − already returned** (sums `SalesReturnItems`), computes refund pro-rata: `ROUND(lineSubtotal × returnQty ÷ soldQty, 2)` + VAT at the **original** rate, inserts `SalesReturns`/`SalesReturnItems`, **adds stock back**, writes `Inventory` (+qty, “Sale Return”), all in one transaction. Exceeding the cap → `RAISERROR`, nothing written.

### Dashboard (AdminDashboardControls.cs:49 `RefreshDashboardMetrics`)
- Fires 8 independent queries **in parallel** with `Task.WhenAll` (today’s sales ₱, transaction count, product count, category count, low-stock count, out-of-stock count, recent stock alerts `sp_GetRecentStockAlerts`, recent transactions `sp_GetRecentTransactions`), then binds grids/labels on the UI thread.
- A timer re-runs it periodically; a re-entrancy flag prevents overlap; it stops after logout/dispose. Low-stock rows are painted yellow/red in `RowPrePaint`. **No chart control** — be ready to say KPIs are cards + grids.
- Money math example for the panel: VAT-inclusive totals are always `Subtotal + ROUND(Subtotal×TaxRate,2)`; `Sales.TotalAmount` stores the VAT-inclusive grand total, `TaxAmount` the tax part, so `TotalAmount − TaxAmount = Subtotal` (that’s why History “Net” = Total − Refunded).

### Products / Inventory / Customers (CRUD)
- Products: `ProductMaintenanceControls` lists; `ProductDetailForm` edits product (+category/supplier/status), `ProductVariantDetailForm` edits SKU/size/color/cost/selling price/reorder/stock/status. Controller validates before any SQL (`ProductController`: SKU/name required, prices/stock/reorder ≥ 0). Procs: `sp_AddProduct/Edit/Delete`, variant equivalents. **Delete is status-based for variants** (`Active/Discontinued`), products `Active/Archived`.
- Inventory: stock is **not edited directly** — adjustments go through `InventoryLogTransactionForm` (reason from `CK_Inventory_Reason` list + notes required, qty > 0 validated) → `sp_InventoryLogTransaction`, which updates `ProductVariants.StockQuantity` **and** appends to the `Inventory` ledger in one proc. That ledger is your audit trail for every sale/return/adjustment.
- Customers: `CustomerManagementControls` + `CustomerDetailForm`; `CustomerController.ValidateCustomer` checks required names, lengths, phone allowed characters, email format, loyalty ≥ 0; duplicate phone/email (unique filtered indexes) converted to friendly messages; **Walk-In (ID 1) cannot be edited/deleted**.

### Reports (ReportsManagementControls.cs)
- Three report types (`ReportType`): **SalesSummary** (period + optional cashier filter, Admin only), **InventoryStock** (snapshot), **InventoryMovement** (period). Custom period enables the date pickers (`GetReportTimeFrame`).
- **Generate** (`btnGenerate_Click:167`) calls `sp_GenerateSalesReport` / `sp_GenerateInventoryStockReport` / `sp_GenerateInventoryMovementReport` (+ KPI procs), binds the grid.
- **Print** draws the same dataset in `reportDocument_PrintPage` (title, period, cashier, table, totals) into Print Preview. **Export Spreadsheet** writes a real **CSV** via `SaveFileDialog` + `ExportToCsvAsync` — open it in Excel on stage to prove it.

### Data layer patterns to quote
- Repositories: `using SqlConnection(Sql…)` per operation from `ConfigurationUtil.GetConnectionString()`, `CommandType.StoredProcedure`, every value a `SqlParameter` (`AddWithValue`), `DataReader` mapped to Model POCOs; TVPs typed (`udt_SaleItemType`, `udt_SalesOrderItemType`, `udt_SaleReturnItemType`).
- Connection profiles: App.config `DatabaseProfile` selects between connection strings (LocalDB default / SQL Server profile); env vars can override without rebuilding.
- Tests: xUnit project `SalesManager.Controller.Tests` (19 files) — controller validation tests + integration tests that run the real procs against a scratch database (sale pricing/stock, returns caps, orders, reports). Mention it when asked “how do you know it works?”

## 4. Panel Q&A Defense Prep (8 toughest questions)

**Q1. “How do you prevent SQL injection? Show me.”**
> Every query in every repository is a stored procedure called with typed `SqlParameter`s — e.g. `SalesRepository` passes `@CustomerID, @TotalAmount, @TaxRate…` and a TVP for the cart; `UserRepository.GetByUsernameAsync` binds `@Username` as a parameter. There is no string-concatenated SQL anywhere. A search text like `' OR 1=1` is sent as a *value*, so it simply matches nothing. (Optional live proof: type it in the POS search.)

**Q2. “Explain your database relationships / ERD. Is it normalized?”**
> 12 tables. `Categories`/`Suppliers` 1→N `Products`; `Products` 1→N `ProductVariants` (SKU unique — size/color/SKU live per variant, so product facts aren’t repeated: 3NF). `Customers` 1→N `Sales` and `SalesOrders`; `Users` 1→N sales/orders/returns/inventory logs (who did it). `Sales` 1→N `SalesItems`; `SalesOrders` 1→N `SalesOrderItems` and 0..1→`Sales` when completed; `SalesReturns` 1→N `SalesReturnItems`→`SalesItems`; `Inventory` is an append-only ledger referencing variant + user + transaction. One deliberate denormalization: `SalesItems.UnitPrice/SubTotal` snapshot the price at sale time, so later price edits never rewrite history. Integrity is enforced by PK/FK + CHECK constraints (stock ≥ 0, amounts ≥ 0, tax 0–1, valid methods/statuses).

**Q3. “What happens if a sale fails halfway — say the second item is out of stock?”**
> Nothing is written. `sp_ProcessSaleTransaction` runs in one transaction (`XACT_ABORT ON`, `TRY/CATCH` → `ROLLBACK` → `THROW`). Stock for *all* lines is taken by a single atomic `UPDATE … OUTPUT … WHERE StockQuantity >= qty AND Status='Active'`; if the priced-row count ≠ cart count it raises an error and the rollback undoes stock, the `Sales` header, items, and ledger rows together. The POS also pre-checks the cart so users see “Only X remaining” before finalizing, but the database is the final authority. SELECT the tables afterwards to prove no partial sale exists.

**Q4. “Two cashiers sell the last piece at the same time?”**
> The atomic UPDATE takes a row lock and only succeeds where `StockQuantity >= Quantity`. The loser gets 0 rows for that variant → count mismatch → error + rollback. Plus `CK_ProductVariants_StockQuantity CHECK (StockQuantity >= 0)` as a backstop. No overselling, no negative stock.

**Q5. “How are discounts and taxes computed? Can the client cheat the total?”**
> The client sends quantities, per-line discounts, the tax rate (config, default 12% VAT), and the *expected* total. The stored procedure **ignores any client-sent price**, re-reads `SellingPrice` from `ProductVariants`, caps each discount at the line gross, computes `Tax = ROUND((Σ qty×price − discounts) × rate, 2)`, and **rejects the sale if the recomputed grand total ≠ the client’s total**. Try changing a price in the debugger — the sale fails closed.

**Q6. “How do you store passwords? What stops username enumeration / brute force?”**
> BCrypt (`SecurityUtil`, work factor 12) — salted adaptive hashing; `Users.HashedPassword` holds `$2a$12$…`, plaintext is never stored or logged. Unknown user and wrong password return the *identical* “Invalid username or password.” Five failures lock the login and close the app; the login screen also self-closes after 5 minutes idle. Roles live in the session (`SessionUtil.RequireRole`) and are re-checked in controllers, not just hidden in the UI.

**Q7. “The rubric requires SAP Crystal Reports. Where is it?”**
> Crystal Reports for Visual Studio only supports .NET Framework, and our app is .NET 8 — Crystal cannot be hosted in-process. So the main app’s Sales History **Crystal Report** button launches a small .NET Framework 4.8 x64 companion, `SalesManager.CrystalViewer` (merged into `master`), with `--sale-id/--user-id/--role` arguments and the connection string via environment. It re-checks ownership (cashiers: own sales only), loads the sale with the same `sp_GetSaleDetails`, and renders our branded `Reports/SalesCore_SalesReport.rpt` in a `CrystalReportViewer` — product/qty/price lines, totals, all verified rendering for real sales. It needs the SAP Crystal runtime (SP25, x64) installed on the PC. It is merged into `master` and verified rendering real sales from the presenting build; the other reports remain `PrintDocument` previews + CSV export.

**Q8. “Why stored procedures + TVPs instead of an ORM/inline SQL? And how do refunds avoid returning more than was sold?”** *(two-in-one, answer both halves)*
> Procs keep multi-table transactions atomic and testable in one place (sale, order-complete, return each = one proc), parameters/TVPs kill injection and type errors, and our xUnit integration tests exercise the real procs against a scratch DB. Cart/order/return lines are passed as typed table-valued parameters (`udt_SaleItemType` etc.), not XML or string building. For refunds, `sp_ProcessSaleReturn` first builds the *returnable* quantity per line = sold − Σ(previous returns), rejects anything beyond it, then refunds pro-rata `ROUND(lineSubtotal × returnQty ÷ soldQty, 2)` plus VAT at the *original* sale rate, restocks, and logs to `Inventory` — capped by construction, in the same transaction.

### Rapid-fire backups
- **“Is it MDI?”** — No: one shell form, sidebar switches `UserControl` screens in a content panel (old screen disposed); create/edit/payment/return screens are modal dialogs. Same UX goal, cleaner lifetime management.
- **“Dashboard charts?”** — Honestly: KPI cards + recent-activity grids + color-coded stock alerts, auto-refreshed by a timer. No chart control; say so before they notice.
- **“Where do errors go?”** — Friendly `MessageBox` for the user; full exception + stack to `SalesManager-Debug.logs` beside the exe via `LoggerUtil` (also records logins, sales, returns).
- **“How is stock audited?”** — `ProductVariants.StockQuantity` is current balance; `Inventory` ledger has one row per movement (±qty, reason, user, reference sale/return) — movements only, never edited.
- **“Can a cashier see another cashier’s sales?”** — No: history/orders/returns queries are always filtered by their `UserID`, and detail/return actions re-check ownership server-side in the controllers.
- **“Users CRUD?”** — Provisioned by the deployment script (`PostDeployment.sql`, BCrypt-hashed seeds); the app intentionally exposes no self-registration. Admit it as a known limitation.
- **“How do you format ₱?”** — `Program.cs` forces `en-PH` culture thread-wide; amounts use `C2` formatting everywhere.

## Closing line for the presenter

> “SalesCore is a layered C# WinForms + MSSQL system: presentation in forms and
> switchable controls, business rules in controllers, and all data through
> parameterized stored procedures — so a sale, an order completion, and a refund
> are each one atomic database transaction with server-recomputed prices, tax,
> and stock. Everything you saw — POS, orders, invoices, returns, history,
> dashboard and reports — runs on that same pipeline.”




