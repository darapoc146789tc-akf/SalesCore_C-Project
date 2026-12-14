# Progress Report Walkthrough — SalesCore (8 minutes)

Simple, rehearsed script for the progress report. You do not need to know C#.
Follow the **CLICK** lines with your mouse. Read the **SAY** lines out loud —
they are already written in short, safe sentences.

> Tone for a *progress report*: "Here is what already works, here is what is left before the final defense."
> That framing is honest and makes a good impression.

---

## Before you present (do this 5 minutes early)

1. Open Visual Studio → open `SalesManager.sln` → press **F5**.
2. Log in as `dongie` / `cashier123` and click around once so the app is warm.
3. Keep these open in the background:
   - `docs/screenshots/` folder (backup pictures if something fails)
   - This file, printed or on your phone
4. Accounts: cashier `dongie` / `cashier123` · admin `admin` / `admin123`
5. ⚠️ **Never leave the login screen idle for 5 minutes** — it closes itself on purpose.
6. Use the PC where the database is already set up (this one). On another laptop you must deploy the database first (`docs/BUILDING.md`).

**What is already in the database** (so you can talk even without clicking):
100 products, 500 variants, 4 customers, 3 sales (INV-000002, 000003, 000004), 1 return (RET-000001).

---

## The 8-minute script

### 0:00 — Opening (20 sec, no clicking)

**SAY:** "Good morning. We are the SalesCore group — Arapoc, Coronia, Nalzaro, and Tuyac.
SalesCore is a sales and inventory system for a small clothing store.
It is built in C# Windows Forms with a Microsoft SQL Server database, and it uses SAP Crystal Reports for the printed sales report.
Today we will show what already works, then what is left before the final defense."

### 0:20 — Login (30 sec)

- **CLICK:** type `dongie` → **Tab** → `cashier123` → **LOGIN**
- **SAY:** "First, login. There are two roles: Cashier and Admin. Each role gets a different menu.
Passwords are stored as one-way hashes, so even we cannot read them. Five wrong attempts closes the app, and it also closes after five idle minutes on this screen."

**Where to find things (memorize this one line):** *the dark blue menu on the left is always there — the top item is always Dashboard.*

### 0:50 — Dashboard (30 sec)

- **CLICK:** **Dashboard** (first item, left menu)
- **SAY:** "This is the cashier dashboard. It shows my sales today, items sold, stock alerts, and my recent transactions. Each user only sees their own numbers."

### 1:20 — Sale at the POS (the main part, ~2 min)

- **CLICK:** **POS** (second item, left menu)
- **CLICK:** **Customer** dropdown (top-left) → choose **Jose Rizal**
- **SAY:** "We pick the customer, then search the product. This search runs inside the database, so it stays fast even with 500 variants."
- **CLICK:** in **Search Product** type `All-Weather Parka` → **Search By:** `Name` → click **Search**
- **CLICK:** click the row **XS / Purple ₱25.39** → click **Add Item** twice (the cart then shows quantity 2)
- **SAY:** "Two pieces, ₱25.39 each — ₱50.78."
- **CLICK:** click that row in the **Sales Cart** → **Apply Discount** → type `5.00` → **Save**
- **SAY:** "After the discount the subtotal is ₱45.78. The system adds 12% VAT — ₱5.49 — so the total is **₱51.27**.
The tax and stock are computed inside the database, not on this screen, so they cannot be edited from the UI."
- **CLICK:** **Payment Method** = **Cash** → **Apply Payment** → type `100.00` → **Save** (Change shows ₱48.73)
- **CLICK:** **Process Sale** → confirm **Yes** → note the **Sale ID** → print receipt? **Yes** → show the receipt → **Close**
- **SAY:** "The sale is saved with its items, its discount, its tax, and the stock is deducted — all in one step. If any part fails, nothing is saved."

> 🛟 **If you get lost:** any product row works. Do quantity `1`, no discount, payment `100`. The same sentences still apply.

### 3:30 — Sales History + Invoice (60 sec)

- **CLICK:** **Sales History** (5th item, left menu)
- **CLICK:** type `Jose Rizal` in **Search** → click **Search**
- **SAY:** "History is searchable by invoice number, customer, or cashier, and filterable by date range and status."
- **CLICK:** **Status** dropdown (right side) → **Completed**, then back to **All Statuses**
- **SAY:** "The status filter applies instantly."
- **CLICK:** select your sale → **View Invoice** → show it → **Close**
- **SAY:** "Every sale has a printable invoice with the SalesCore header, the items, the discount, the VAT, and the total."

### 4:30 — Crystal Report (30 sec, optional)

- **CLICK:** select the sale → **Crystal Report** (or use the **Crystal Report** button on the POS screen right after the sale)
- **SAY:** "This is the SAP Crystal Reports version of the sales report — the official report required by our subject. It has the cashier, customer, every item with its unit price and discount, subtotal, VAT, total, payment method, amount paid and change.
Crystal only runs on classic .NET Framework, so we made it a small separate viewer that our app launches with the sale number."
- **CLICK:** close the Crystal window
- 🛟 **If a warning appears:** "This PC needs the SAP Crystal runtime" → skip it and show `docs/screenshots/crystal-sale-report.png`.

### 5:00 — Returns (40 sec)

- **CLICK:** **Returns** (6th item, left menu)
- **SAY:** "Returns is where refunds live. A cashier sees only their own returns; the admin sees all of them."
- **CLICK:** **Method** dropdown → **Cash** → then back to **All Methods**
- **SAY:** "We can filter by refund method and date range. A return can never exceed what was actually sold — the database enforces that — and stock goes back automatically."

> Show an existing return if there is one. **Do not process a new return during the progress report** — it is the riskiest step and not needed today.

### 5:40 — Sales Orders (40 sec)

- **CLICK:** **Sales Orders** (4th item, left menu)
- **SAY:** "A sales order is a reservation — it does not touch stock yet.
When the customer confirms, we press Complete Order and it becomes a real sale and invoice. Pending orders can also be cancelled."
- **CLICK:** **+ New Order** → point at the form (Customer, Product, Quantity, Add Item, Save Order) → **Cancel**
- **SAY:** "The product box also filters as we type, so we do not scroll through 500 items."

### 6:20 — Admin side + Reports (60 sec)

- **CLICK:** **Logout** (last item) → **Yes** → log in as `admin` / `admin123`
- **SAY:** "As Admin we get two extra menus — Inventory and Customers — and Products becomes full management: add, edit, delete."
- **CLICK:** **Products** → search `Parka` → **Search** → **SAY:** "Stock already reflects the sale and the return."
- **CLICK:** **Customers** → search `Ana` → **SAY:** "Customers are managed here. The Walk-In customer is protected — it cannot be edited or deleted."
- **CLICK:** **Reports** → **Report Type** = `Sales Summary` → **Report Period** = `Daily` → **Generate**
- **SAY:** "Reports show total sales, items sold, and average sale, with a cashier filter for the admin."
- **CLICK:** **Print Report** → show the preview → **Close**
- **CLICK:** **Export Spreadsheet** → point at the saved CSV file → **SAY:** "The same report can be exported to Excel."

### 7:20 — Quick code tour (40 sec, two stops only)

Stop the app first: **Shift+F5** (or close the app window).

1. **CLICK:** Solution Explorer → `SalesManager.UI` → `Forms` → double-click **`LoginForm.cs`**
   - **SAY:** "This is the login screen as we designed it. Every button and text box here was dragged from the Toolbox with the mouse — the layout is not typed by hand."
2. Right-click `LoginForm.cs` → **View Code** (or press **F7**)
   - **SAY:** "Each screen has two files: the `.Designer.cs` is made automatically from our drag-and-drop layout, and this file is our own code — for example, check the password, then open the correct dashboard."
3. Solution Explorer → `SalesManager.DB` → `StoredProcedures` → double-click **`sp_ProcessSaleTransaction.sql`**
   - **SAY:** "And this is where the real work happens: the database computes the 12% VAT, saves the sale and its items, and deducts stock in one transaction. The screen only displays the result."

> **Say this one sentence somewhere in the code part:** "The screen takes the order, the Controller checks the rules, the Repository talks to the database, and the stored procedure does the work — each part has one job."

### 8:00 — Closing (20 sec)

- **SAY:** "So today: secure login and roles, POS with discount and tax, sales orders, invoices, returns with automatic restock, inventory, customers, reports, the Crystal report, and search and filters on every screen — with 190 automated tests passing.
Before the final defense we still need dashboard charts, a user-management screen, loyalty points, and the installer. Thank you."

---

## If you are running late or nervous — the 3-minute safe version

1. **Login** as `dongie` → 1 sentence about roles.
2. **Sales History** → search `Ana` → **View Invoice** → close.
3. **Sales Orders** → show the list → 1 sentence ("reservation becomes a sale").
4. **Returns** → **Method** = Cash → 1 sentence ("refunds are capped").
5. **Logout** → login as `admin` → **Reports** → **Generate** → **Print Report** → close.
6. Closing paragraph.

That covers every major requirement without typing a single amount.

---

## Answers to likely questions (one line each)

| Question | Your answer |
|---|---|
| What database? | Microsoft SQL Server (LocalDB), 12 tables, and stored procedures for every operation. |
| Why stored procedures? | Security, speed, and transactions — the tax and stock update together, all or nothing. |
| How is tax computed? | 12% VAT inside `sp_ProcessSaleTransaction` in the database; the screen only shows the result. |
| Can a cashier see another cashier's sales? | No — their queries are always filtered by their own user ID, and the app re-checks ownership. |
| Why is Crystal separate? | SAP Crystal Reports for Visual Studio does not run on .NET 8, so it is a small .NET Framework viewer that our app launches with the sale number. |
| Is it secure? | Passwords are BCrypt-hashed, roles are enforced on every screen, five failed logins close the app, and every SQL call uses typed parameters — no string-built SQL. |
| Is it tested? | Yes — 190 automated tests, all passing. |
| What is left? | Dashboard charts, a user-management screen, loyalty-point accrual, and the installer — plus final polishing and testing. |

---

## Recovery lines (if something goes wrong)

- **App closed by itself** → "The login screen has a security timeout. Let me reopen it." → **F5** → log in quickly.
- **Crystal warning** → "This machine needs the SAP runtime; here is the saved output." → show `docs/screenshots/crystal-sale-report.png`.
- **A list looks empty** → set **From** to a month ago and **To** to today → **Refresh**.
- **A dialog you do not recognize** → press **Esc** or click **Cancel**. Never click **Yes** on Delete.
- **Nothing happens after a click** → wait 3 seconds (it is querying the database), then click once more.
- **Totally lost** → click **Dashboard** (top-left of the menu). It always works and resets the screen.

---

## Practice checklist (do this twice today)

- [ ] Login → Dashboard → POS → add 2 items → discount → payment → **Process Sale** → receipt
- [ ] Sales History → search the name → Status filter → View Invoice
- [ ] Logout → admin → Reports → Generate → Print Report
- [ ] Say the opening and closing paragraphs out loud once
- [ ] Time yourself: the whole thing should land at 7–9 minutes

---

# ✂ Printable cheat card — keep this in your hand

```
SALESCORE — 8 MIN

1  LOGIN  dongie / cashier123        "hashed passwords, two roles, 5-min timeout"
2  DASHBOARD                          "my sales today, my transactions"
3  POS      Jose Rizal → search All-Weather Parka → XS Purple ₱25.39
            Add Item ×2 → Apply Discount 5.00 → Cash → Payment 100.00
            → PROCESS SALE → Yes → receipt Yes → close
            "₱50.78 − 5.00 = 45.78 + VAT 5.49 = 51.27 — tax computed in the database"
4  SALES HISTORY  search Jose Rizal → Status: Completed → back to All
            → select sale → VIEW INVOICE → close
5  CRYSTAL REPORT on the sale        "official SAP report, separate viewer"
6  RETURNS   Method: Cash → All      "refunds capped, stock returns automatically"
7  SALES ORDERS  show list → + New Order → point → CANCEL
            "reservation turns into a sale when completed"
8  LOGOUT → admin/admin123           "Admin adds Inventory + Customers"
   PRODUCTS search Parka · CUSTOMERS search Ana
   REPORTS Sales Summary + Daily → GENERATE → PRINT REPORT → close
9  SHIFT+F5  → LoginForm.cs (drag-and-drop) → F7 code view
            → sp_ProcessSaleTransaction.sql
            "screen takes order, controller checks rules, repository fetches,
             stored procedure does the work"
10 CLOSE  "what works today / what is left: charts, users UI, loyalty, installer"

NEVER: process a return live · click Yes on Delete · idle on login 5 minutes
IF LOST: click DASHBOARD
```
