# SalesCore — Simple Demo Script (click-by-click)

For presenters who are not C# experts. Total time: about 10–12 minutes.
Every step says **CLICK** (what to press) and **SAY** (what to tell the panel).

---

## Before you start (presenter checklist)

1. Open Visual Studio → open the solution `SalesManager.sln`.
2. Press **F5** (Run). The SalesCore login screen appears.
   (Or run the Release exe.)
3. Login accounts:

   | Username | Password | Role |
   |---|---|---|
   | `dongie` | `cashier123` | Cashier (demo everything as cashier first) |
   | `admin` | `admin123` | Admin (extra menus: Products, Inventory, Customers, Reports) |

4. ⚠️ Do not leave the login screen idle for 5 minutes — it closes by itself for security.
5. If anything breaks during the demo, the screenshots in `docs/screenshots/` are your backup pictures.

---

## Part 1 — Login (30 seconds)

- **CLICK:** Type `dongie` → press **Tab** → type `cashier123` → click **LOGIN**.
- **SAY:** "First we log in. There are two kinds of users: Cashier and Admin. They do not see the same menus. A cashier cannot open the admin pages like Products and Inventory. Passwords are hashed, so the database never stores plain-text passwords."

## Part 2 — Dashboard (30 seconds)

- **CLICK:** Click **Dashboard** in the left sidebar.
- **SAY:** "The dashboard shows my sales today, items sold, stock alerts, and my recent transactions. Each user only sees their own numbers. This is the first screen after login."

## Part 3 — Making a sale at the POS (3 minutes, the main demo)

- **CLICK:** Click **Point of Sale** in the sidebar.
- **CLICK:** Customer dropdown → choose **Jose Rizal**.
- **CLICK:** In the search box type `All-Weather Parka`, filter = **Name**, click **Search**.
- **SAY:** "We search products by name or category. The search runs in the database, so even with 500 product variants it is fast."
- **CLICK:** Click the **XS / Purple ₱25.39** row → click **Add Item** twice (the cart shows qty 2).
- **SAY:** "Two items: 2 × ₱25.39 = ₱50.78."
- **CLICK:** Select the cart row → **Apply Discount** → enter `5.00` → Save.
- **SAY:** "After a ₱5.00 discount the subtotal is ₱45.78. The system adds 12% VAT (₱5.49), so the total is **₱51.27**."
- **CLICK:** Payment method = **Cash** → **Apply Payment** → enter `100.00` → Save. (Change should show ₱48.73.)
- **CLICK:** **Process Sale** → click **Yes** on the confirm dialog.
- **CLICK:** If asked "print a receipt?" → **Yes** → the receipt preview shows the SalesCore receipt → **Close**.
- **SAY:** "The discount, tax, and stock deduction are computed inside the database in one safe step. The screen only displays the result, so the math cannot be tampered with."

## Part 4 — Sales History, Invoice, and Crystal Report (2 minutes)

- **CLICK:** Click **Sales History** in the sidebar.
- **CLICK:** Search box type `Jose Rizal` → click **Search**. Your new sale appears.
- **CLICK:** Try the **Status** dropdown → choose **Completed**. (The list filters instantly.)
- **SAY:** "Sales History is searchable by invoice number, customer, or cashier, and filterable by date range and status."
- **CLICK:** Select your sale → **View Invoice**. Show the invoice → Close.
- **CLICK:** Select the sale again → click **Crystal Report**.
- **SAY:** "This opens our SAP Crystal Reports viewer — the official printed sales report with the SalesCore header, cashier, customer, every item with its unit price and discount, subtotal, VAT, total, payment method, amount paid and change. Crystal Reports is the reporting tool required by our subject."
  (If the demo PC has no Crystal runtime, a friendly message appears and the app keeps working — just continue.)
- **SHORTCUT:** The same report is one click away on the POS screen: after **Process Sale**, click the **Crystal Report** button under SALE SUMMARY. It opens the sale you just made.

## Part 5 — Return and refund (1.5 minutes)

- **CLICK:** In Sales History, select the same sale → **Return / Refund**.
- **CLICK:** Set the return quantity to **1**, Refund Method = **Cash**, Reason = `Damaged item` → **Process Return**.
- **SAY:** "Refund is ₱25.64 (₱22.89 item + ₱2.75 tax). The system will not let you return more than what was sold, and the stock goes back automatically."
- **CLICK:** After refreshing Sales History, the sale now shows **Partially Refunded**.
- **CLICK:** Click **Returns** in the sidebar → **Method** dropdown → **Cash**. Your return shows.
- **SAY:** "Returns have their own screen with search, date range, and method filter."

## Part 6 — Sales Order (1.5 minutes)

- **CLICK:** Click **Sales Orders** → **New Order**.
- **CLICK:** Customer = **Ana Reyes**. In the product combo, type `Slim Fit` (it filters as you type) → choose **S / Purple ₱36.17** → Add, quantity **1** → **Save Order**.
- **SAY:** "A sales order is a reservation. It does not deduct stock yet."
- **CLICK:** Back in the list, select the order → **Complete Order** → payment `100.00`, Cash → confirm.
- **SAY:** "Completing the order turns it into a real sale and invoice. You can also cancel a pending order."

## Part 7 — Logout, login as Admin (30 seconds)

- **CLICK:** **Logout** (click Yes if it asks to confirm).
- **CLICK:** Log in as `admin` / `admin123`.
- **SAY:** "As Admin we get two extra menus — Inventory and Customers — and Products becomes full management with add, edit, and delete. Reports also unlocks every report type and the cashier filter."

## Part 8 — Admin screens (2 minutes, move fast)

- **CLICK:** **Products** → search `Parka`, filter **Name** → Search.
  - **SAY:** "Stock reflects the sale and return: we sold 2 and returned 1."
- **CLICK:** **Inventory** → try the filter dropdown (Name/SKU/Category/Supplier) and Search once.
- **CLICK:** **Customers** → search `Ana`. (The Walk-In customer is protected — it cannot be edited or deleted.)
- **CLICK:** **Reports** → Report Type = **Sales Summary**, Period = **Daily** → **Generate**.
  - **CLICK:** **Print Report** to show the printable report.
  - **CLICK:** **Export Spreadsheet** to save a CSV (Excel) file.
  - **SAY:** "Reports can be printed or exported to Excel. The Crystal Report we showed earlier is the official per-invoice report."

## Part 9 — Code tour in Visual Studio (2–3 minutes)

Stop the app first (Shift+F5, or just close the app window), so the panel can see Visual Studio.

### 9.1 The drag-and-drop screens

- **OPEN:** Solution Explorer → `SalesManager.UI` → `Forms` → double-click **`LoginForm.cs`**.
  - **SAY:** "This is where the login screen is drawn. Every button and text box was dragged from the Toolbox on the left. We arrange the screen with the mouse — no typing needed for the layout."
- **DO (safe, 30 seconds):** View → **Toolbox** (Ctrl+Alt+X) → drag a **Button** onto the form.
  - **DOUBLE-CLICK** the button you just dropped.
  - **SAY:** "Visual Studio automatically creates the click code for the button. It jumps straight to the new code. That is how every button in our system works: drag it, double-click it, then write what it should do."
  - ⚠️ **Press Ctrl+Z to undo** the test button so the project stays unchanged.
- **OPEN:** Right-click `LoginForm.cs` → **View Code** (or click the file and press F7).
  - **SAY:** "The screen has two files: the `.Designer.cs` file is auto-generated from our drag-and-drop layout, and this `.cs` file is our own code — for example, 'check the username and password, then open the right dashboard.'"

### 9.2 How a button click reaches the database (plain analogy)

- **SAY this analogy:** "Think of a restaurant. The **screen** is the waiter who takes the order. The **Controller** is the head waiter/manager who checks the rules. The **Repository** is the staff who fetches things. The **database stored procedure** is the recipe in the kitchen. The waiter never cooks."

- **OPEN:** `SalesManager.UI` → `UserControls` → **`PointOfSalesControls.cs`** → find `btnSearch_Click`.
  - **SAY:** "When the cashier clicks Search, this code asks the SalesController for products."
- **OPEN:** `SalesManager.Controller` → **`SalesController.cs`**.
  - **SAY:** "The Controller holds the business rules."
- **OPEN:** `SalesManager.Repository` → **`SalesRepository.cs`**.
  - **SAY:** "The Repository is the only part that talks to the database. It sends safe, typed parameters — typed text can never break or hack the query."
- **OPEN:** `SalesManager.DB` → `StoredProcedures` → **`sp_ProcessSaleTransaction.sql`**.
  - **SAY:** "This is the recipe: it computes the 12% VAT, saves the sale and its items, and deducts stock — all in one step. If any part fails, nothing is saved."

### 9.3 Our new filter code (30 seconds)

- **OPEN:** `SalesManager.UI` → `UserControls` → **`SalesHistoryControls.cs`** → find `ApplyFilter`.
  - **SAY:** "This is the code for the Status dropdown we used in the demo. It filters the already-loaded list instantly, with no new database call."

### 9.4 Crystal viewer (30 seconds)

- **OPEN:** `SalesManager.CrystalViewer` → **`ReportForm.cs`** and **`SaleReportData.cs`**.
  - **SAY:** "Crystal Reports only works on classic .NET Framework, so the viewer is a small separate program. Our main app launches it and passes the sale number. It reads the sale from the database and prints the Crystal report."

### Closing line

- **SAY:** "That is SalesCore: secure login, POS with discount and tax, sales orders, history with invoice and Crystal Report, capped returns with automatic restock, inventory, customers, and reports — all connected to one database."

---

## Quick file map (where to click in Solution Explorer)

| What you want to show | Open this |
|---|---|
| Login screen (drag-and-drop) | `SalesManager.UI → Forms → LoginForm.cs` (double-click = designer) |
| Point of Sale screen + code | `SalesManager.UI → UserControls → PointOfSalesControls.cs` |
| Status filter code | `SalesManager.UI → UserControls → SalesHistoryControls.cs` → `ApplyFilter` |
| Business rules (Controller) | `SalesManager.Controller → SalesController.cs` |
| Database talker (Repository) | `SalesManager.Repository → SalesRepository.cs` |
| Tax + stock recipe (SQL) | `SalesManager.DB → StoredProcedures → sp_ProcessSaleTransaction.sql` |
| Crystal viewer | `SalesManager.CrystalViewer → ReportForm.cs` |
| Crystal template | `SalesManager.CrystalViewer → Reports → SalesCore_SalesReport.rpt` (just show the filename) |

## If something goes wrong

- Login screen closed itself → just run the app again (F5) and log in quickly.
- Crystal Report button shows a warning → that PC needs the SAP Crystal runtime; skip Crystal and show `docs/screenshots/crystal-sale-report.png` instead.
- Search shows no rows → check the date range (From/To) covers today, then click Refresh.
