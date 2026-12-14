# SalesCore — Complete Progress Presentation Script

This is the full, rehearsed walkthrough for the IT13 progress report. It follows
one product from setup to sale to report, so the audience sees a real business
process instead of disconnected screens.

* **Full run:** about 15–16 minutes.
* **Short run (8 minutes):** use the cut list near the end.
* **What to click and what to say** are separated. Read the **SAY** lines out
  loud; they already name the requirement being shown.
* Screenshots are in `docs/screenshots/` as a backup if anything fails.

> The system is a **Sales Management System**, so the story is: an admin sets up
> the product, stock and customer; a cashier sells it; the store takes a return;
> and the manager reads the reports.

---

## Before you present (5 minutes early)

1. Open Visual Studio, open `SalesManager.sln`, press **F5** once so the app is
   warm, then close and reopen it if you changed code. The POS **Crystal Report**
   button only appears in a build made after this feature was added.
2. Check that SQL Server / LocalDB is running and the login screen appears.
3. Log in once as `admin` / `admin123` and once as `dongie` / `cashier123`,
   then log out. This proves both accounts work.
4. Open `docs/screenshots/` in a file explorer as a backup.
5. Confirm the SAP Crystal runtime is installed on this PC. If the Crystal
   window does not open, the app shows a friendly warning; use
   `docs/screenshots/crystal-sale-report.png` instead.
6. Keep this file on your phone or printed. Do not leave the login screen idle
   for 5 minutes — it closes itself on purpose.

### Demo data card

| Item | Value |
|---|---|
| Admin login | `admin` / `admin123` |
| Cashier login | `dongie` / `cashier123` |
| Product to add | `Demo Hoodie` (use a new name each rehearsal) |
| Category / Supplier | `Outerwear` / `Global Apparel Corp` |
| Variant SKU | `DEMO-HOODIE-M-BLK` |
| Variant | Size `M`, Color `Black`, Stock `20`, Reorder `5` |
| Unit price / Cost | `199.00` / `120.00` |
| Customer to add | `Demo` `Buyer`, `09171234567`, `demo.buyer@example.com` |
| Sale | 2 units, discount `10.00`, pay `500.00` |
| Expected totals | Subtotal `398.00`, Discount `10.00`, VAT `46.56`, Total `434.56`, Change `65.44` |

> The totals above assume the default 12% VAT and a unit price of `199.00`.
> If you change the price, just read the numbers from the screen — do not
> announce totals you have not checked.

### Practice runs

Do at least three runs before the real presentation:

1. **Run 1 — read only.** Open every screen and read the script out loud. Do not
   save anything.
2. **Run 2 — full flow.** Use `Rehearsal Hoodie A` and `Rehearsal Buyer A`.
   Add the product and variant, adjust stock, add the customer, make the sale,
   take the return, open the reports and Crystal.
3. **Run 3 — timed.** Use `Rehearsal Hoodie B`. Do it without reading, and note
   which step made you pause.

Use a different name each run (`A`, `B`, `C`, then `Demo Hoodie` for the real
one). Sales and returns cannot be deleted by design, but that is fine — they are
your proof that the database really saved the transactions.

Before the real presentation, you may delete practice products and customers
that have no sales (Products → select → **Delete Product**; Customers → select →
**Delete Customer**). Do not delete anything that already has a sale.

---

## Timeline

| Time | Section | Requirement it proves |
|---|---|---|
| 0:00 | Opening | Project scope |
| 1:00 | Login + validation | Login/authentication, validation, error handling |
| 2:00 | Admin dashboard | Dashboard |
| 3:00 | Add product + variant | CRUD, validation, search, database design |
| 5:30 | Inventory adjustment | Functional transaction, audit trail |
| 6:30 | Add customer | CRUD, customer transactions |
| 7:30 | Switch to cashier | Roles, navigation |
| 8:00 | POS sale + receipt + Crystal | POS, discounts/taxes, invoice/receipt, Crystal |
| 11:00 | Sales history + invoice + return/refund | Sales history, returns, refunds |
| 13:00 | Reports | Reports/summaries, search/filter |
| 14:00 | Point out the 8 Sales requirements | Sales scope (8/8) |
| 14:30 | Closing | All remaining requirements |

---

## 0:00 — Opening (1 minute)

**SAY:**

> "Good morning. Our assigned system is a **Sales Management System**, and we
> called it **SalesCore**. It is a **C# Windows Forms** application connected to
> **Microsoft SQL Server**.
>
> It has login and roles, a dashboard, product and customer records, a
> point-of-sale screen with discounts and 12% VAT, printed receipts and invoices,
> sales orders, returns and refunds, reports, and an **SAP Crystal Report**.
>
> Today I will follow one item from setup to sale to report, and then show where
> every requirement is covered."

**SAY (name the eight Sales requirements early):**

> "For the Sales scope, the eight requirements are: **Point of Sale, sales
> orders, invoices and receipts, customer transactions, discounts and taxes,
> sales returns, refunds, and sales history and reports.** I will point to each
> one as it appears."

**SAY (progress framing):**

> "The core sales process is working end to end. What is left before the final
> defense is packaging, some visual polish, and wider test coverage."

---

## 1:00 — Login, authentication and validation (1 minute)

**CLICK:** type username `admin`, type a **wrong** password, click **LOGIN**.

**SHOW:** the message **"Invalid username or password. Please try again."**

**SAY:**

> "The system rejects invalid credentials with a clear message. Passwords are
> stored as **BCrypt hashes**, never as plain text. After five failed attempts
> the app locks for security, and the login screen also closes after five
> minutes of inactivity."

**CLICK:** correct password `admin123` → **LOGIN**.

**SHOW:** the admin dashboard.

**SAY:**

> "There are two roles. **Admin** can manage products, inventory, customers and
> store-wide reports. **Cashier** can sell and can only see their own sales.
> The role is checked in the controller, not just hidden on the screen."

**Requirement hit:** login and user authentication; data validation; error
handling; proper navigation.

---

## 2:00 — Admin dashboard (1 minute)

**CLICK:** **Dashboard** in the left menu (it is already open).

**SHOW / POINT:**

* **Today's Sales**
* **Total Products**
* **Low Stock Alerts**
* **Recent Transactions**
* **Recent Stock Alerts**

**SAY:**

> "The admin dashboard is the store overview: today's sales, how many products
> exist, which items are low or out of stock, and the latest transactions and
> stock alerts. Every number is read from SQL Server through stored procedures,
> so it is not hard-coded."

**SAY:**

> "The cashier gets a different dashboard: their own sales today, items sold,
> stock alerts and their recent transactions. Same database, role-based view."

**Requirement hit:** dashboard; database integration; user-friendly interface.

---

## 3:00 — Add a product and a variant (2.5 minutes)

**CLICK:** **Products** in the left menu.

**SHOW:** **Master List** on the left and **Variant List** on the right.

**SAY:**

> "A product is the general item, like a hoodie. A **variant** is the exact
> sellable version — size, color and SKU. **SKU** means Stock Keeping Unit: the
> unique code for that exact version. Stock and price live on the variant."

### 3a. Show validation first

**CLICK:** **Add Product**.

**CLICK:** **Save Product** while the name is empty.

**SHOW:** **"Please enter a name for the product."**

**SAY:**

> "The controller refuses an empty product name. Validation is not only in the
> form; the business layer checks it too."

### 3b. Fill in the product

**CLICK / TYPE:**

| Field | Value |
|---|---|
| Product Name | `Demo Hoodie` (or `Rehearsal Hoodie C`) |
| Category | `Outerwear` |
| Supplier | `Global Apparel Corp` |
| Status | `Active` |

**CLICK:** **Save Product**.

**SHOW:** **"Product successfully added!"** → **OK** → the new row appears.

### 3c. Add the variant

**CLICK:** the new **Demo Hoodie** row in **Master List** so it is highlighted.

**CLICK:** **Add Variant**.

**CLICK / TYPE:**

| Field | Value |
|---|---|
| SKU | `DEMO-HOODIE-M-BLK` |
| Size | `M` |
| Color | `Black` |
| Stock Quantity | `20` |
| Reorder Level | `5` |
| Unit Price | `199.00` |
| Cost Price | `120.00` |
| Status | `Active` |

**CLICK:** **Save Variant**.

**SHOW:** **"Product variant successfully added!"** → **OK** → the variant row
appears with stock `20` and price `199.00`.

### 3d. Show search, edit and delete

**CLICK:** **Search Product** → type `Demo` → **Search By:** `Name` →
**Search**.

**SHOW:** only the demo product is listed.

**CLICK:** **Edit Product** → the form opens with the saved values → **Close
Window** (or change the supplier and save, if you want to show an edit).

**CLICK:** **Delete Product** → the confirmation appears → click **No**.

**SAY:**

> "This is full CRUD: create, read, update and delete. I am cancelling the
> delete because this product already has a variant and will be used in the
> sale. Delete is guarded so records that are in use are not removed silently."

> **Tip:** if **Delete Product** shows a database error instead of a friendly
> message because the variant exists, just say: "It is protected because it is
> already in use," click OK, and move on. Do not spend time on it.

**Requirement hit:** CRUD; data validation; search and filtering; database
design and relationships (product → variants).

---

## 5:30 — Inventory adjustment (1 minute)

**CLICK:** **Inventory** in the left menu.

**CLICK:** **Search** box → type `DEMO-HOODIE-M-BLK` → **Search By:** `SKU` →
**Search**.

**SHOW:** the variant row with its stock, reorder level and status.

**CLICK:** the row to select it → **Adjust Stock**.

**CLICK / TYPE:**

| Field | Value |
|---|---|
| Reason | `Found Stock` |
| Quantity Change | `5` |
| Notes | `Physical count during demo` |

**CLICK:** the **Log Transaction** button on the form.

**SHOW:** the success message → **OK**.

**CLICK:** search the SKU again (`DEMO-HOODIE-M-BLK`, **Search By:** `SKU`,
**Search**) and click the demo row.

**SHOW / POINT:** the **History Log List** gains a row with `+5`, the reason,
your user and the time. The product list now shows stock `25`.

**SAY:**

> "An inventory adjustment is a real transaction: it changes the stock and writes
> an audit record with the reason, the user and the time. Sales and returns also
> move stock, and negative stock is blocked."

**Requirement hit:** functional transactions; data validation; reports and
records; database relationships.

---

## 6:30 — Add a customer (1 minute)

**CLICK:** **Customers** in the left menu.

**CLICK:** **Add Customer**.

**CLICK / TYPE:**

| Field | Value |
|---|---|
| First Name | `Demo` |
| Last Name | `Buyer` |
| Phone | `09171234567` |
| Email | `demo.buyer@example.com` |
| Loyalty Points | `0` |

**CLICK:** **Save Customer**.

**SHOW:** **"Customer successfully added!"** → **OK**.

**CLICK:** **Search Customer** → type `Demo` → **Search By:** `Name` →
**Search**.

**SHOW:** the new customer row.

**SAY:**

> "Customers are real records with validated phone and email. The POS also has a
> default Walk-in customer, so a sale does not require a name. Loyalty points are
> stored here for future use."

> **Optional validation (10 seconds):** click **Add Customer**, type only the
> first name, click **Save Customer** → "First name and last name are required."
> Then click **Close Window**.

**Requirement hit:** CRUD; customer transactions; data validation; search and
filtering.

---

## 7:30 — Switch to the cashier (30 seconds)

**CLICK:** **Logout** → **Yes**.

**SHOW:** the login screen returns.

**CLICK:** login as `dongie` / `cashier123`.

**SHOW:** the cashier dashboard.

**SAY:**

> "The cashier has a different menu and a different dashboard. They cannot open
> product maintenance or adjust inventory. This is role-based navigation, and
> the restriction is enforced again in the controller."

**Requirement hit:** login/authentication; proper navigation; user-friendly
interface.

---

## 8:00 — Point of Sale, receipt and Crystal Report (3 minutes)

**CLICK:** **POS** in the left menu.

**CLICK:** **Customer** dropdown → `Demo Buyer`.

**CLICK:** **Payment Method** → `Cash`.

**CLICK:** **Search Product** → type `Demo Hoodie` → **Search By:** `Name` →
**Search**.

**SHOW:** the variant row with **Unit Price 199.00** and **Stock 25**.

### 8a. Build the cart

**CLICK:** the product row in **Product Selection** → **Add Item**.

**SHOW:** one line in **Sales Cart**, `Total Items 1`, `Subtotal 199.00`.

**CLICK:** the cart row to select it → **Update Quantity** → press **Ctrl+A** in
the field, type `2` → **Save**.

**SHOW:** `Total Items 2`, `Subtotal 398.00`.

**CLICK:** the cart row → **Apply Discount** → press **Ctrl+A**, type `10.00` →
**Save**.

**SHOW:** `Discount 10.00`, `Tax 46.56`, `Grand Total 434.56`.

### 8b. Show the payment validation

**CLICK:** **Process Sale**.

**SHOW:** **"Insufficient payment amount. Please ensure the payment covers the
total amount due."**

**SAY:**

> "The system will not save a sale that is not fully paid."

### 8c. Pay and finalize

**CLICK:** **Apply Payment** → press **Ctrl+A**, type `500.00` → **Save**.

**SHOW:** `Payment 500.00`, `Change 65.44`.

**CLICK:** **Process Sale** → confirmation **Yes**.

**SHOW:** **"Sale finalized successfully! Sale ID: …"** → **OK**.

**SHOW:** **"Would you like to print a sale receipt?"** → **Yes**.

**SHOW:** the receipt preview with the SalesCore header, items, discount, VAT,
total, payment and change → close the preview.

**SAY:**

> "This is the receipt. The sale saved the header and the items, deducted the
> stock, and calculated the VAT — all inside one database transaction. If any
> step fails, the whole sale is rolled back, so stock and sales cannot get out of
> step. The server also recalculates the tax, so a tampered client total is
> rejected."

### 8d. Open Crystal from the POS

**CLICK:** **Crystal Report** (the button under **SALE SUMMARY**).

**SHOW:** the **SalesCore Sales Report (INV-…)** window.

**POINT:**

* Cashier
* Invoice number
* Customer
* Date and time
* Each item with unit price and discount
* Total items
* Subtotal, discount, VAT and **TOTAL**
* Payment method, amount paid and change

**SAY:**

> "This is the required **SAP Crystal Report**. It opens straight from the POS
> for the sale we just made. It contains the cashier, invoice, customer, every
> item with its unit price and discount, subtotal, VAT, total, payment method,
> amount paid and change — and the refunded amount if the sale is returned.
>
> Crystal Reports only supports the classic .NET Framework, so we built a small
> companion viewer. The main app passes the sale ID, and the viewer re-checks
> that the cashier owns the sale."

**CLICK:** close the Crystal window.

**Requirement hit:** Point of Sale; invoices and receipts; customer
transactions; discounts and taxes; functional transactions; SAP Crystal Report;
error handling.

---

## 11:00 — Sales history, invoice and return/refund (2 minutes)

**CLICK:** **Sales History**.

**CLICK:** **Search** box → type `Demo Buyer` → **Search**.

**SHOW:** the new sale at the top, with its invoice number, total and refund
column.

**SAY:**

> "Sales History reads every saved sale. It can search by invoice number,
> customer or cashier, and filter by date range and status — Completed,
> Partially Refunded or Refunded."

### 11a. Printable invoice

**CLICK:** the new sale row → **View Invoice**.

**SHOW:** the invoice with the items, discount, VAT, payment method, amount paid,
change and any refunds → **Close**.

**SAY:**

> "This is the printable invoice. It is generated from the saved sale, not typed
> by hand."

### 11b. Partial return and refund

**CLICK:** the sale row → **Return / Refund**.

**CLICK:** the item row → in the **Return Quantity** column type `1`.

**CLICK:** **Refund Method** → `Cash`.

**CLICK:** **Reason** → type `Customer changed size`.

**SHOW:** the **Refund Total** preview.

**CLICK:** **Process Return** → **OK** on the success message.

**SAY:**

> "This is a partial return: one of the two units. The system limits the
> quantity to what is still returnable, puts the stock back, and records the
> refund with the method and reason. A fully refunded sale cannot be returned
> again."

**SHOW:** the sale row now shows the refund and the status changes.

> **Optional (20 seconds):** click the same sale → **Crystal Report** again and
> point at the refund line. This proves the report also includes refunds.

**Requirement hit:** sales history; invoices; sales returns; refunds; customer
transactions; data validation.

---

## 13:00 — Reports and summaries (1 minute)

**CLICK:** **Reports** in the left menu.

**CLICK:** **Report Type** → `Sales Summary`.

**CLICK:** **Report Period** → `Daily` (or `Custom` with today's date).

**CLICK:** **Generate**.

**SHOW / POINT:**

* **Total Sales**
* **Items Sold**
* **Average Sale**
* the report grid with the sales rows

**SAY:**

> "Reports come from stored procedures, not from the screen's memory. The Sales
> Summary supports Daily, Weekly, Monthly, Yearly and Custom periods, and an
> admin can filter by cashier."

**CLICK:** **Report Type** → `Inventory Stock` → **Generate**.

**SHOW:** stock, reorder level and low-stock rows.

**CLICK:** **Export Spreadsheet** → save the CSV → **Save**.

**SHOW:** the saved confirmation.

**CLICK:** **Print Report** → the print preview opens → close it.

**SAY:**

> "The report can be exported to a spreadsheet for Excel and printed. There is
> also an Inventory Movement report for stock history."

**Requirement hit:** reports and summaries; search and filtering; database
integration; user-friendly interface.

---

## 14:00 — Point out the 8 Sales requirements (1 minute)

Use this when the panel reads the Sales scope list. It follows their exact order.
**Point at the screen named, say the line, move on.** Print this table and hold
it during the presentation.

| # | Requirement | Point at | Say |
|---|---|---|---|
| 1 | **Point of Sale (POS)** | POS screen: product list, cart, **SALE SUMMARY** | "This is the Point of Sale: the cashier searches a product, builds the cart, sets quantity, applies a discount, takes payment and shows the change." |
| 2 | **Sales orders** | Left menu → **Sales Orders**: the list, **+ New Order**, **Complete Order**, **Cancel Order** | "Sales orders are pending commitments. They become a paid sale when completed or can be cancelled, and stock only moves when the order is completed." |
| 3 | **Invoices and receipts** | The printed **receipt** preview; then **Sales History** → select a sale → **View Invoice** | "Every sale produces a thermal receipt, and Sales History opens a printable invoice with the items, discount, VAT, payment and change." |
| 4 | **Customer transactions** | POS **Customer** dropdown; **Customers** screen; Sales History search by customer | "Sales are tied to a customer record, with a Walk-in default. The customer's purchases can be searched in Sales History." |
| 5 | **Discounts and taxes** | POS **SALE SUMMARY**: **Discount**, **Tax**, **Grand Total** | "The discount is applied to the line, and 12% VAT is calculated on the discounted subtotal. The server recalculates the tax before saving." |
| 6 | **Sales returns** | Sales History → **Return / Refund**: **Return Quantity** and **Reason** | "A sale can be returned partially or fully with a reason, and the returned stock goes back into inventory." |
| 7 | **Refunds** | **Return / Refund**: **Refund Method** and **Refund Total**; Sales History **Refunded** column | "The refund is recorded with its method and capped at the amount that is still returnable. A fully refunded sale cannot be returned again." |
| 8 | **Sales history and reports** | **Sales History** filters; **Reports**: Sales Summary / Inventory Stock / Inventory Movement | "Sales History is searchable by invoice, customer, cashier, date and status. Reports summarize sales and inventory and can be exported or printed." |

### Fast 60-second navigation order

If you want to point at all eight without jumping around, use this route:

1. **POS** → points **1**, **4** and **5** (cart, Customer dropdown, SALE SUMMARY).
2. **Sales Orders** → point **2** (list and the three buttons).
3. **Sales History** → select the sale → **View Invoice** → points **3** and the
   history part of **8**.
4. **Sales History** → **Return / Refund** → points **6** and **7** (Return
   Quantity, Reason, Refund Method, Refund Total).
5. **Reports** → point the rest of **8** (report type, period, Generate, Export,
   Print).

**SAY after the eight:**

> "That is all eight Sales requirements, and each one is working in the same
> system."

---

## 14:30 — Closing and requirement recap (1 minute)

**SAY:**

> "To summarize the general requirements: this is a C# Windows Forms app with
> MSSQL, an SAP Crystal Report, login and authentication, dashboards, CRUD,
> validation, search and filtering, proper navigation, functional transactions,
> reports, error handling, a user-friendly interface, and a properly related
> database.
>
> For the Sales scope, we just pointed out all eight: POS, sales orders, invoices
> and receipts, customer transactions, discounts and taxes, sales returns,
> refunds, and sales history and reports.
>
> The core flow is complete. The remaining work is packaging and an installer,
> dashboard charts, and more automated tests before the final defense."

**If asked about the database design, SAY:**

> "There are 13 related tables: Users, Customers, Suppliers, Categories,
> Products, ProductVariants, Inventory, Sales, SalesItems, SalesOrders,
> SalesOrderItems, SalesReturns and SalesReturnItems. Primary keys and foreign
> keys enforce the relationships, and stored procedures handle the transactions."

---

## Requirements coverage cheat sheet

Read one line per requirement if the panel is checking items off.

### General requirements (14/14)

| Requirement | Where it was shown | One-line proof |
|---|---|---|
| C# Windows Forms | Whole demo | "The client is C# Windows Forms." |
| Database integration (MSSQL) | Login, dashboard, products, POS, reports | "Every screen reads and writes SQL Server through stored procedures." |
| SAP Crystal Report | POS button and Sales History | "The sale opens as an SAP Crystal Report with full details." |
| Login and user authentication | Login screen | "BCrypt passwords, 5-attempt lockout, 5-minute idle timeout, two roles." |
| Dashboard | Admin and cashier dashboards | "Role-based KPIs and recent activity." |
| CRUD | Products, variants, customers | "We added, searched, edited and attempted to delete records." |
| Data validation | Login, product name, customer, payment | "Bad input is rejected with a clear message." |
| Search and filtering | Products, inventory, customers, history, orders, reports | "Every list has search and filters." |
| Proper navigation | Sidebar and logout | "Role-based sidebar; logout returns to login." |
| Functional transactions | Sale, stock adjustment, return | "Sale, stock and refund changes are saved atomically." |
| Reports or summaries | Reports screen and Crystal | "Sales Summary, Inventory Stock, Inventory Movement." |
| Error handling | Wrong login, insufficient payment, guarded delete | "Friendly messages; errors are logged; the app keeps running." |
| User-friendly interface | Whole demo | "Consistent layout, large readable controls, clear labels." |
| Proper database design and relationships | Products → variants → stock → sales | "13 related tables with primary and foreign keys." |

### Sales Management scope (8/8)

| Scope item | Where it was shown | One-line proof |
|---|---|---|
| Point of Sale (POS) | POS screen | "Search, cart, quantity, discount, payment and change." |
| Sales orders | Sales Orders screen (shown or mentioned) | "Pending order → completed sale or cancelled; stock moves only on completion." |
| Invoices and receipts | Receipt preview and View Invoice | "Thermal receipt and printable invoice." |
| Customer transactions | Customers and POS customer dropdown | "Customer records, walk-in default, purchase history." |
| Discounts and taxes | POS summary | "Line discount and 12% VAT, recalculated on the server." |
| Sales returns | Return / Refund form | "Partial or full return with a reason." |
| Refunds | Return / Refund form | "Cash/Card/GCash/Bank Transfer refund, capped at the returnable amount." |
| Sales history and reports | Sales History and Reports | "Search by invoice/customer/cashier/date/status; sales and inventory reports." |

---

## If you only have 8 minutes

Keep the same story but cut the setup details:

1. **Login (45 sec):** one wrong password, then admin.
2. **Dashboard (30 sec):** point at the four KPIs.
3. **Products (1 min 30 sec):** add the product and variant only. Say "full CRUD
   and validation are here" without the delete demo.
4. **Inventory (30 sec):** adjust `+5` and point at the history row.
5. **Customers (30 sec):** add the customer, no search demo.
6. **POS (2 min 30 sec):** add 2 units, discount 10, pay 500, process, receipt,
   Crystal.
7. **Sales History + return (1 min):** invoice, then return 1 unit.
8. **Reports (30 sec):** Sales Summary → Generate.
9. **Closing (30 sec):** read the requirement summary; for the eight Sales items,
   use the fast 60-second route if you have an extra minute.

Skip the sales order demo and the product edit/delete demo. Mention them in the
closing instead.

---

## Optional sales order demo (1.5 minutes)

Do this **after** the POS sale if you have time, or instead of the POS sale if
the panel specifically asks about orders.

**CLICK:** **Sales Orders** → **+ New Order**.

**CLICK / TYPE:**

| Field | Value |
|---|---|
| Customer | `Demo Buyer` |
| Product | `Demo Hoodie … M / Black` |
| Quantity | `1` |
| Discount | `0` |

**CLICK:** **Add Item** → **Save Order**.

**SHOW:** **"Sales order created successfully. Order No.: SO-……"** → **OK**.

**CLICK:** the new order row → **Complete Order**.

**SHOW:** the payment form → **Payment Method** `Cash` → **Payment Amount**
`300.00` → **Complete Payment**.

**SHOW:** **"Order … completed. Sale ID: … Total: … Change: …"**.

**SAY:**

> "A sales order is a pending commitment. It does not touch stock until it is
> completed, and completing it creates the same kind of paid sale as the POS.
> Cancelling it leaves the stock alone."

**Requirement hit:** sales orders; functional transactions; invoices and
receipts (the completed order becomes a sale).

---

## Recovery plan

| If this happens | Do this | Say this |
|---|---|---|
| The app will not start or the database is down | Show the screenshots in `docs/screenshots/` | "The database server on this PC is not running; here are the verified screenshots." |
| The Crystal window shows a runtime warning | Show `docs/screenshots/crystal-sale-report.png` | "This PC does not have the Crystal runtime; the report is verified on the build PC." |
| The product search returns nothing | Click **Refresh** / clear the search box | "The filter is still active; let me clear it." |
| The product name already exists | Use the rehearsal name or add a suffix | "I will use a fresh demo name." |
| Payment is still too low | **Apply Payment** again with `500.00` | "The system is correctly refusing an underpayment." |
| The return says fully refunded | Pick a different sale, or skip the return | "That sale was already fully returned; the rule is working." |
| Login locks after five attempts | Close and reopen the app | "The lockout is a security feature." |
| You ran out of time | Jump to Reports → Crystal → closing | "The remaining screens are in the documentation." |
| The POS Crystal button is missing | You are running an old build; restart from Visual Studio (F5) | "The button is in the latest build." |

---

## Likely questions and short answers

| Question | Answer |
|---|---|
| Why is Crystal a separate window? | SAP Crystal Reports only supports .NET Framework, so the .NET 8 app launches a small .NET Framework 4.8 viewer with the sale ID. |
| Where is the data? | Microsoft SQL Server, 13 related tables, accessed through stored procedures. |
| Is the tax added or included? | Added to the discounted subtotal; the default is 12% VAT and it is configurable in `App.config`. The server recalculates it before saving. |
| Can a cashier see another cashier's sales? | No. The controller and the Crystal viewer both check ownership. |
| Can stock go negative? | No. The controller validates quantity, and the sale procedure checks stock inside the transaction. |
| What if the app crashes during a sale? | The sale and the stock update are in one transaction, so both roll back. |
| Is the password secure? | It is hashed with BCrypt; plain passwords are never stored. |
| What is a SKU? | Stock Keeping Unit — the unique code for one exact product variant (size + color). |
| What is still missing? | An installer, dashboard charts, and more automated tests; the core flow is complete. |
| Why two dashboards? | Admin sees store-wide data; cashier sees only their own work. |

---

## Final practice checklist

Print or copy this and tick it during the last rehearsal.

- [ ] App starts and both accounts log in.
- [ ] Wrong password shows the friendly error.
- [ ] Product is added and appears in the master list.
- [ ] Variant is added with stock `20` and price `199.00`.
- [ ] Product search filters correctly.
- [ ] Inventory `+5` shows in the history log.
- [ ] Customer is added and searchable.
- [ ] Logout returns to login; cashier login works.
- [ ] POS search finds the demo product.
- [ ] Cart shows 2 items and subtotal `398.00`.
- [ ] Discount `10.00` gives total `434.56`.
- [ ] Underpayment is rejected.
- [ ] Payment `500.00` gives change `65.44`.
- [ ] Sale finalizes and the receipt preview opens.
- [ ] POS **Crystal Report** opens the correct sale.
- [ ] Sales History finds `Demo Buyer`.
- [ ] Invoice opens and closes.
- [ ] Return of 1 unit succeeds and the status changes.
- [ ] Sales Summary generates and exports.
- [ ] You can say the 14 general and 8 sales requirements without reading.
- [ ] Screenshots folder is open as backup.
