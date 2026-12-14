# SalesCore Requirements Checklist

Legend: `[x]` done and verified in code · `[~]` partial / caveat (say it honestly) · `[ ]` still to do before presenting.

Demo accounts: `admin/admin123` (Admin) · `dongie/cashier123`, `rhenamae/cashier123` (Cashier)

## A. General System Requirements

### Architecture & Database
- [x] **C# Windows Forms app** — layered: UI (`Forms/`, `UserControls/`) -> Controller (business rules) -> Repository (ADO.NET) -> Model POCOs; `Program.cs` starts `LoginForm` with en-PH culture
- [x] **MSSQL integration** — `ConfigurationUtil.GetConnectionString()`: env `SALESMANAGER_CONNECTION_STRING`, else App.config `DatabaseProfile` (LocalDB default `(localdb)\MSSQLLocalDB / SalesManager.DB`)
- [x] **Parameterized queries only** — stored procedures + `SqlParameter` everywhere (`SalesRepository.cs`, `UserRepository.cs`); no SQL string concatenation
- [x] **Proper DB design** — 12 tables, IDENTITY PKs, FKs (Products->Categories/Suppliers; ProductVariants->Products; Sales->Customers/Users; SalesItems->Sales/ProductVariants; Orders/Returns chains; Inventory ledger), CHECK constraints (stock >= 0, amounts >= 0, tax 0-1, roles/methods/statuses), unique SKU/username/phone/email
- [x] **Normalization talking point ready** — variants separate from products; price snapshot on SalesItems explained as deliberate history preservation

### Security & Users
- [x] **Login/authentication** — `LoginForm.btnLogin_Click` -> `UserController.AuthenticateAsync` -> BCrypt verify (work factor 12, `SecurityUtil`); unified invalid-credentials message
- [x] **Brute-force protection** — 5 failed attempts lock/close app; 5-minute login inactivity timeout
- [x] **Roles & session** — `SessionUtil` singleton (`RequireLogin`, `RequireRole`); Admin vs Cashier shells; cashiers limited to own sales/orders/returns
- [ ] **Users CRUD screen** — MISSING UI by design: users seeded in `PostDeployment.sql` (admin + 2 cashiers). Talking point: "provisioned by DBA script, no self-registration"

### Screens & Functionality
- [x] **Dashboard** — `AdminDashboardControls`/`CashierDashboardControls`: Today's Sales, transactions, product/category counts, low-stock + out-of-stock cards, Recent Stock Alerts/Transactions grids, timer auto-refresh
- [~] **Charts** — PARTIAL: KPI cards + grids + color-coded alerts only; no chart controls. Admit before panel asks
- [x] **CRUD Products/Variants** — `ProductMaintenanceControls`, `ProductDetailForm`, `ProductVariantDetailForm`; `sp_Add/Edit/DeleteProduct(+Variant)`
- [x] **CRUD Customers** — `CustomerManagementControls`, `CustomerDetailForm`; Walk-In customer protected from edit/delete
- [x] **CRUD Categories/Suppliers** — managed inside product forms (`CategoryController`, `SupplierController`)
- [x] **Data validation (3 layers)** — UI TryParse/MessageBox; controller rules (required fields, qty > 0, discount >= 0, stock caps, duplicates); DB CHECKs + proc RAISERROR
- [x] **Search & filtering** — POS search (Name/Category), History date range + invoice/customer search, product/inventory/customer/order searches; instant dropdown filters on History (Status), Returns (Method), Orders (Status); text search applies on Search-button click
- [x] **Navigation** — shell form + sidebar `LoadScreen()` panel switching (old control disposed); modal dialogs for create/edit/payment/return. Not classic MDI — say so
- [x] **Atomic transactions** — `sp_ProcessSaleTransaction`, `sp_CompleteSalesOrder`, `sp_ProcessSaleReturn`: BEGIN TRAN + TRY/CATCH ROLLBACK, atomic stock UPDATE...OUTPUT, header+lines+Inventory ledger in one commit
- [x] **Error handling** — try/catch in handlers, friendly MessageBoxes, `LoggerUtil` file log (`SalesManager-Debug.logs`)
- [x] **User-friendly UI** — consistent shell, confirm dialogs, peso `C2` formatting, double-click invoice, print previews

### Reports
- [x] **Reports/summaries** — `ReportsManagementControls`: Sales Summary / Inventory Stock / Inventory Movement; Generate, Print Report, Export Spreadsheet (CSV)
- [x] **Receipts/invoice printing** — POS thermal receipt (dynamic height); `SalesInvoiceForm` multi-page print
- [x] **SAP Crystal Report** — merged into `master` and verified live from the presenting build (`SalesManager.CrystalViewer` net48 sidecar + `SalesCore_SalesReport.rpt`; **Crystal Report** buttons on POS and Sales History). The report shows cashier, customer, items with unit price/discount, subtotal, VAT, total, payment method, amount paid, change and any refund. Caveat: the demo PC needs the SAP SP25 x64 runtime installed and the viewer files beside the exe; without them the button shows a friendly warning and the app is unaffected

## B. Sales Management Scope

- [x] **Point of Sale** — `PointOfSalesControls`: customer combo (Walk-In first), product search by Name/Category, cart, qty/discount/payment modals, Cash/Card/GCash/Bank Transfer
- [x] **Sales orders** — create Pending (`SalesOrderForm`), complete via payment (`sp_CompleteSalesOrder`), cancel Pending only (`sp_CancelSalesOrder`)
- [x] **Invoices & receipts** — POS receipt print; History -> View Invoice -> `SalesInvoiceForm` print preview
- [x] **Customer transactions** — CustomerID on every sale/order/return; History searchable by customer; customer CRUD
- [x] **Discounts & taxes** — per-line discount (never negative, capped in proc); VAT from App.config `TaxRate` default 12%; totals recomputed server-side
- [x] **Sales returns** — `SalesReturnForm` -> `sp_ProcessSaleReturn` (capped at sold minus already returned)
- [x] **Refunds** — pro-rata refund + original-rate VAT; SalesReturns/SalesReturnItems written; stock restored; History shows Refunded/Net/status
- [x] **Sales history & reports** — `SalesHistoryControls` (dates/search/refund banner) + `ReportsManagementControls` (print + CSV)

## C. Before the Progress Report (remaining to-dos)

- [x] Commit + push `docs/DEFENSE_ROADMAP.md` and this checklist (done — on GitHub `master`)
- [ ] Rehearse the full 10-12 min demo once on the presentation machine (script in DEFENSE_ROADMAP.md section 2)
- [ ] Confirm demo PC: LocalDB running, `SalesManager.DB` seeded, VS Release build works
- [ ] Log in promptly on stage (5-min login inactivity timer)
- [ ] Assign who presents each module + who answers each Q&A (section 4 of roadmap)
- [x] Decide Crystal framing — **merged into `master`**; present it live (Sales History → Crystal Report). Demo PC needs the SAP SP25 x64 runtime installed + viewer files beside the exe

## D. Honest Talking Points (partials to admit first)

- [ ] Dashboard: KPIs/grids, no charts
- [ ] Users: seeded only, no management screen
- [ ] Crystal: in main build via .NET Framework sidecar; needs SP25 runtime + viewer files beside the exe (missing = friendly warning only, app unaffected)
- [ ] Search: text search still applies on Search-button click, not per-keystroke (dropdown filters are instant)
- [ ] Loyalty points: field + validation exist, accrual per sale not implemented
- [ ] Navigation: panel switching + modals, not MDI

## E. Sign-off

- [ ] Presenter A rehearsed: login/POS/receipt
- [ ] Presenter B rehearsed: orders/history/return
- [ ] Presenter C rehearsed: dashboard/reports/admin + Q&A
- [ ] Backup: screenshots in README (`docs/screenshots/`, 19) + GitHub repo link ready if live demo fails
