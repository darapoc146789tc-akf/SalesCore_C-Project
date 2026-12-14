# Demo Click Track — every click in order

No speeches here. Just clicks, in order, with what you should see after each one.
Anything in `( )` is what confirms the click worked.

**Before step 1:** the database must already be set up on this PC (it is).
If using Visual Studio, press **F5** instead of step 1.

---

## PART A — Log in as Cashier

| # | Click | You should see |
|---|---|---|
| 1 | Double-click `SalesManager.UI.exe` (or press **F5** in Visual Studio) | SalesCore login window |
| 2 | Click the **Username** box, type `dongie` | text appears |
| 3 | Press **Tab**, type `cashier123` | dots appear |
| 4 | Click **LOGIN** | Cashier dashboard opens, full screen |

> If you need more time, log in again — the login screen closes after 5 idle minutes.

## PART B — Dashboard

| # | Click | You should see |
|---|---|---|
| 5 | Left menu → **Dashboard** (top item) | "My Sales Today", "Items Sold", "Stock Alerts", "My Recent Transactions" |

## PART C — Point of Sale (the main demo)

| # | Click | You should see |
|---|---|---|
| 6 | Left menu → **POS** (2nd item) | Product search on the left, SALE SUMMARY on the right |
| 7 | **Customer** dropdown (top left) → **Jose Rizal** | name shows in the box |
| 8 | **Search Product** box → type `All-Weather Parka` | text appears |
| 9 | **Search By:** dropdown → **Name** | "Name" selected |
| 10 | Click **Search** | product list fills with Parka rows |
| 11 | Click the row **XS / Purple ₱25.39** | row is highlighted blue |
| 12 | Click **Add Item** | cart (bottom grid) shows 1 item |
| 13 | Click **Add Item** again | cart quantity becomes **2** |
| 14 | Click **inside the cart row** (on the item name) | cart row highlighted |
| 15 | Click **Apply Discount** | small dialog: "Enter Discount (₱):" |
| 16 | Type `5.00` → click **Save** | Discount ₱5.00, Subtotal ₱45.78, Tax ₱5.49, Grand Total **₱51.27** |
| 17 | **Payment Method** dropdown (right panel) → **Cash** | "Cash" selected |
| 18 | Click **Apply Payment** | dialog: "Enter Payment (₱):" |
| 19 | Type `100.00` → click **Save** | Payment ₱100.00, Change **₱48.73** |
| 20 | Click **Process Sale** | confirm box: "Are you sure you want to finalize the sale?" |
| 21 | Click **Yes** | "Sale finalized successfully! Sale ID: …" — **write this number down** |
| 22 | Click **OK** | "Would you like to print a sale receipt?" |
| 23 | Click **Yes** | receipt preview window opens |
| 24 | Click **Close** (or the red **X**) on the preview | back to POS, cart is empty |
| 24a | *(Optional)* Click **Crystal Report** — the button under **SALE SUMMARY** | "SalesCore Sales Report (INV-…)" window with the full report for the sale you just made |

> The **Crystal Report** button under SALE SUMMARY always opens the last sale you processed in this run. For older sales, use Sales History (Part E).

> 🛟 If the total will not match: do step 12 **once** instead of twice, skip the discount (step 14–16), and pay `100`.
> Say the same thing: "tax and stock are computed in the database."

## PART D — Sales History + Invoice

| # | Click | You should see |
|---|---|---|
| 25 | Left menu → **Sales History** (5th item) | date pickers, Search box, Status dropdown, list of sales |
| 26 | Click **Search** box, type `Jose Rizal` | text appears |
| 27 | Click **Search** | your new sale is at the top, "Completed" |
| 28 | **Status** dropdown → **Completed** | list shrinks to completed sales — then set it back to **All Statuses** |
| 29 | Click your sale row | row highlighted |
| 30 | Click **View Invoice** | invoice window: invoice no., customer, items, VAT, total |
| 31 | Click **Close** | back to Sales History |

## PART E — Crystal Report (optional, 20 sec)

| # | Click | You should see |
|---|---|---|
| 32 | Click the same sale row | row highlighted |
| 33 | Click **Crystal Report** | "SalesCore Sales Report (INV-…)" window: cashier, customer, items, unit price/discount, subtotal, VAT, total, payment and change |
| 34 | Close that window | back to Sales History |

> 🛟 If a warning says the viewer is missing: click **OK** and show `docs/screenshots/crystal-sale-report.png`.

## PART F — Sales Orders (optional but impressive)

| # | Click | You should see |
|---|---|---|
| 35 | Left menu → **Sales Orders** (4th item) | order list, "0 pending" or more, **+ New Order** |
| 36 | Click **+ New Order** | "New Sales Order" window |
| 37 | **Customer** dropdown → **Ana Reyes** | name selected |
| 38 | Click the **Product** box → type `Slim Fit` → click the suggestion **S / Purple ₱36.17** | product selected |
| 39 | Leave **Quantity** at `1` | — |
| 40 | Click **Add Item** | item appears in the list, Total ₱36.17 + VAT |
| 41 | Click **Save Order** | "Sales order created successfully. Order No.: SO-…" |
| 42 | Click **OK** | new order appears in the list as **Pending** |
| 43 | Click that order row | row highlighted |
| 44 | Click **Complete Order** | "Complete Sales Order" window: Amount Due, Payment Amount, Payment Method |
| 45 | Type `100` in **Payment Amount**, choose **Cash** | Change updates |
| 46 | Click **Complete Payment** | "Order … completed. Sale ID … Total … Change …" |
| 47 | Click **OK** | the order now shows **Completed** |

> 🛟 Skip PART F entirely if you are short on time. Nothing after it depends on it.

## PART G — Returns (view only — do not process)

| # | Click | You should see |
|---|---|---|
| 48 | Left menu → **Returns** (6th item) | "Returns & Refunds", date range, Search, **Method** |
| 49 | **Method** dropdown → **Cash** | list filters instantly — set back to **All Methods** |
| 50 | Click the return row (RET-000001) | row highlighted |
| 51 | Click **View Return Details** | return window: refund amount, method, reason |
| 52 | Click **Close** | back to Returns |

> ⚠️ Never click "Return / Refund" → "Process Return" during the progress report. Viewing is enough.

## PART H — Switch to Admin

| # | Click | You should see |
|---|---|---|
| 53 | Left menu → **Logout** (last item) | "Are you sure you want to logout?" |
| 54 | Click **Yes** | login window returns |
| 55 | Type `admin` → **Tab** → `admin123` → **LOGIN** | Admin dashboard, extra menu items |

## PART I — Products, Inventory, Customers

| # | Click | You should see |
|---|---|---|
| 56 | Left menu → **Products** (2nd) | Product Maintenance with Search |
| 57 | **Search Product** box → `Parka` → **Search** | Parka products; stock reflects the sale |
| 58 | Left menu → **Inventory** (3rd) | Product List, Search By, Adjust Stock |
| 59 | **Search By:** → **Name**, type `Parka`, click **Search** | stock rows appear |
| 60 | Left menu → **Customers** (4th) | Customer Management with Search |
| 61 | **Search Customer** → `Ana` → **Search** | Ana Reyes row; Walk-In is protected |

## PART J — Reports

| # | Click | You should see |
|---|---|---|
| 62 | Left menu → **Reports** (8th) | Report Type, Report Period, Processed By, **Generate** |
| 63 | **Report Type** → **Sales Summary** | selected |
| 64 | **Report Period** → **Daily** | selected |
| 65 | Click **Generate** | KPI cards (Total Sales, Items Sold, Average Sale) + rows |
| 66 | Click **Print Report** | print preview window with the report |
| 67 | Close the preview (red **X**) | back to Reports |
| 68 | Click **Export Spreadsheet** | Save dialog: `Export_…csv` |
| 69 | Click **Save** | "Report successfully exported to: …" |
| 70 | Click **OK** | done — report saved as a CSV you can open in Excel |

## PART K — Stop and show code (optional, 40 sec)

| # | Click | You should see |
|---|---|---|
| 71 | Close the app window (or **Shift+F5** in Visual Studio) | back to Visual Studio |
| 72 | Solution Explorer → `SalesManager.UI` → `Forms` → **double-click `LoginForm.cs`** | the login screen in the designer |
| 73 | Right-click `LoginForm.cs` → **View Code** (or **F7**) | C# code behind the screen |
| 74 | Solution Explorer → `SalesManager.DB` → `StoredProcedures` → double-click **`sp_ProcessSaleTransaction.sql`** | the SQL that computes VAT and stock |

## PART L — Finish

| # | Click | You should see |
|---|---|---|
| 75 | Close Visual Studio tabs / app | you are done |

---

## Emergency clicks (when something goes wrong)

| Problem | Click this |
|---|---|
| App closed itself | Run again (F5 or the exe), log in fast |
| Lost in the menus | **Dashboard** — always the top item on the left |
| A list looks empty | Set **From** to a month ago, **To** to today, click **Refresh** |
| A dialog you do not understand | Press **Esc** or click **Cancel** |
| Nothing happens after a click | Wait 3 seconds, click once more |
| Wrong quantity in the cart | Select cart row → **Update Quantity** → type the number → **Save** |
| Wrong item in the cart | Select cart row → **Void Item** → **Yes** |
| Payment too low at Process Sale | **Apply Payment** again with a bigger amount |
| Crystal Report says "No sale has been processed" | Process a sale first, or open any sale from **Sales History** and click **Crystal Report** |

## Cheat numbers (so you do not freeze)

- Parka **XS / Purple ₱25.39** × 2 = ₱50.78 → minus ₱5.00 = **₱45.78**
- VAT 12% = **₱5.49** → Grand Total **₱51.27**
- Pay ₱100.00 → Change **₱48.73**
- Order item: **Slim Fit / S / Purple ₱36.17**, quantity 1, pay ₱100
- Existing return: **RET-000001**, Cash, ₱69.74
