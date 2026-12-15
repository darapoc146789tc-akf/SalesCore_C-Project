# SalesCore final defense | 15-minute demonstration

**Story:** A customer buys two packs of shirts. A separate one-pack order is completed by mistake. The customer returns one pack from the original purchase, and the manager voids the duplicate order. At the end, the customer has **one pack**, the store has **nine packs**, and the customer has paid **₱217.28 net**.

## Presenter cue card

| Time | Suggested presenter | Route | Handoff |
|---|---|---|---|
| 0:00–3:30 | Dongie Ana Marie Arapoc | Admin → Dashboard → Customers → Products → Inventory | 10 packs, 60 shirts |
| 3:30–7:30 | Sophia Khym Tuyac | Cashier → POS → Crystal → Sales Orders → Sales History | Two different invoice numbers |
| 7:30–11:00 | Rhena Mae Nalzaro | Manager → Sales History → Returns | One partial refund, one void |
| 11:00–15:00 | Ian Miguel Coronia | Admin → Sales History → Inventory → Reports → database | 9 packs, 54 shirts, ₱217.28 net |

**Write these down as the system generates them.** Use the actual numbers, not the first rows in the grids.

| Reference | Number | Identifying amount |
|---|---|---:|
| A — original cash sale | `INV-______` | ₱434.56 |
| B — separate card order | `SO-______` → `INV-______` | ₱222.88 |
| Refund against A | `RET-______` | ₱217.28 |
| Void against B | `RET-______` | ₱222.88 |

## Before the timer starts

- Use a **demo database**. These steps save real transactions. Build the viewer and UI, start SalesCore, and open an existing Crystal document to check the runtime. See [setup](../README.md#getting-started) and [demo logins](../README.md#demo-accounts).
- Use a fresh suffix for every rehearsal. This script uses `01`: **Demo Tee 01**, **TEE-06-01**, **Demo Buyer 01**. Keep VAT at 12%. Start with all report windows closed.
- Prepare SSMS on the same database with the query in section 4. Keep the [verification checklist](REQUIREMENTS_CHECKLIST.md) and [screenshots](../README.md#screenshots) available.
- Nominate one person to record A, B and both receipt numbers. Finish each role with **Logout → Yes**. Export any PDF you want to keep before logging out.

## 1. Admin | Set up the sale — 0:00–3:30

**Opening:** “SalesCore is our C# Windows Forms sales system for a clothing store. We'll follow one customer's purchase from checkout through a return, then use SQL Server and Crystal Reports to verify what changed.”

1. **Login and Dashboard.** Enter `admin` with an incorrect password **once**. Show the rejection, then sign in correctly. Point to today's sales, transaction count and low-stock alerts. Note the starting figures so earlier demonstrations are not mistaken for today's exercise.
2. **Customers → Add Customer.** Enter first name `Demo`, last name `Buyer 01`, loyalty points `0`. Leave optional contact details blank. Click **Save Customer**. Search by **Name** for `Buyer 01`, select the row, then **Edit Customer**. Add `buyer01@example.com` and save. Change the email suffix on repeat runs.
3. **Demonstrate deletion safely.** Add a separate `Practice Temporary` customer with no transactions. Search for `Temporary`, verify the selected name, then **Delete Customer → Yes**. Keep Demo Buyer for checkout. This demonstrates create, read, update and delete.
4. **Products → Add Product.** Enter `Demo Tee 01`, category **T-Shirts & Polos**, status **Active**, then **Save Product**. Search by **Name** and select the new product in the upper table. Click **Add Variant** above the lower table.
5. **Show the unit controls before entering a price.** Select **Piece**, then **Pack**. Point out that **Contains** and **Count per pack** appear immediately. Enter:

   | SKU | Size / color | Selling unit | Contains | Count | Cost | Price | Stock | Reorder level |
   |---|---|---|---|---:|---:|---:|---:|---:|
   | `TEE-06-01` | M / Black | Pack | Piece | 6 | ₱100 | ₱199 | 10 | 2 |

6. Point to **10 packs = 60 pieces** in the preview. Click **Save Variant**. Open **Inventory**, search by **SKU** for `TEE-06-01`, and select the row. Show the initial receipt for 10 packs.

**Handoff:** “One quantity means one sealed pack of six shirts. The ₱199 price is per pack. Let's see whether checkout deducts the correct stock.”

## 2. Cashier | Sell, print and complete an order — 3:30–7:30

1. Sign in as `dongie`. Open **POS**, select **Demo Buyer 01**, search by **Name** for `Demo Tee 01`, verify the SKU and click **Add Item**. Select the cart line → **Update Quantity → 2 → Save**. Select the line again → **Apply Discount → 10 → Save**. The discount is ₱10 for the whole line.
2. **Read out the checkout:** “Two packs cost ₱398. After ₱10 off, the taxable amount is ₱388. Twelve percent VAT adds ₱46.56, making the total ₱434.56.”
3. **Show validation.** Select **Cash → Apply Payment**, replace the amount with `400`, save and click **Process Sale**. Show the insufficient-payment message and dismiss it. The cart remains intact. Replace the payment with `500` using **Apply Payment**. Check **₱65.44 change**. Click **Process Sale → Yes** once.
4. **Crystal invoice A.** Record its `INV-` number. Point to the customer, cashier, two packs / 12 pieces, discount, VAT, cash and change. Show the **Print** button and export a PDF using the viewer toolbar. Close the viewer. Stock is now **8 packs**.
5. **Sales Orders → + New Order.** Select the same customer and product, quantity `1`, discount `0`. Click **Add Item**. Add the note `Duplicate pickup order – demonstration`, then **Save Order**. Record the `SO-` number. Filter **Pending**, select it and click **View Items**. Point out that saving an order has not yet reduced stock.
6. Close the details, select the pending order → **Complete Order**. Choose **Card**, enter the exact amount `222.88` and click **Complete Payment**. Dismiss the confirmation. Record the new Crystal **invoice B**. Stock is now **7 packs**. If the order disappears under Pending, switch to **Completed**.
7. **Sales History.** Search for `Buyer 01` using today's dates. Show both invoices. Select A → **Invoice · Crystal** to demonstrate reprinting. Leave it open and log out to show that the session's viewer closes.

**Handoff:** “The cashier can reprint their own invoices. We'll switch to Manager for two different corrections: a physical return on A and a duplicate transaction on B.”

## 3. Manager | Return one pack and void the duplicate — 7:30–11:00

1. Sign in as `manager`. Show that the menu focuses on **Sales History** and **Returns**. Search for **invoice A**, verify **Cash / ₱434.56**, then click **Return / Refund**.
2. Enter `1` under **Return Qty** and press **Tab** to update the preview. Choose **Cash**, enter `Wrong size – one sealed pack returned` and check **₱217.28** before clicking **Process Return** once. Record the `RET-` number. Show the Crystal receipt with the original invoice, reason and refund method.
3. **Explain the amount:** “Half of the discounted ₱388 is ₱194. We also return ₱23.28 VAT, for ₱217.28 total.” Close Crystal. Show **Partially Refunded** and **Net ₱217.28** in history. Stock is now **8 packs**.
4. Clear the previous search and choose **All Statuses**. Search for **invoice B**, verify **Card / ₱222.88 / Completed**, then **Void Sale**. Enter `Duplicate pickup order` → **Confirm Void → Yes**. Show the Crystal void receipt and record its `RET-` number. The entire pack returns to stock: **9 packs**.
5. **Returns.** Choose **Cash** to find the partial refund, then **Card** to find the void. Select a record → **View Return Details**, then **Receipt · Crystal** to reprint. Use **View Original Sale** on the void record to show the **Voided Invoice**.

**Handoff:** “A return reverses selected quantities. A void reverses an entire untouched sale using its original payment method. Both leave records. Let's reconcile those records against inventory.”

## 4. Admin | Reconcile the records — 11:00–15:00

1. Sign back in as `admin`. **Sales History → All Statuses** → today's dates → search `Buyer 01`. Show the two rows side by side:

   | Invoice | Original | Reversed | Net | Status |
   |---|---:|---:|---:|---|
   | A | ₱434.56 | ₱217.28 | **₱217.28** | Partially Refunded |
   | B | ₱222.88 | ₱222.88 | **₱0.00** | Voided |

2. **Inventory → SKU → `TEE-06-01` → Search.** Select the row. Read the movement log in chronological order: **10 − 2 − 1 + 1 + 1 = 9 packs**, or **54 shirts**. The customer kept one pack of six.
3. **Reports → Sales Summary → Daily → Generate.** Show the row for A and verify B is excluded. Click **Crystal Report**. Close the viewer and use **Export Spreadsheet** to save a CSV. Generate **Inventory Stock** and **Inventory Movement** to show the current balance and its supporting entries.

   **Important:** Sales Summary shows sales before refunds and excludes voids. Use **Sales History → Net** for the after-refund amount. Other transactions may contribute to dashboard and report totals.

4. **Show MSSQL in SSMS.** Change the SKU below if needed. Run this read-only query in the demo database. Point out the product-to-variant and sale-to-line relationships. The returned quantity includes the void.

   ```sql
   SELECT p.ProductName, v.SKU, v.SellingUnit, v.StockQuantity,
          s.SaleID, si.Quantity AS Sold, COALESCE(r.Qty, 0) AS Returned,
          s.PaymentMethod, s.TotalAmount
   FROM dbo.Products AS p
   JOIN dbo.ProductVariants AS v ON v.ProductID = p.ProductID
   JOIN dbo.SalesItems AS si ON si.VariantID = v.VariantID
   JOIN dbo.Sales AS s ON s.SaleID = si.SaleID
   OUTER APPLY (
       SELECT SUM(ri.Quantity) AS Qty
       FROM dbo.SalesReturnItems AS ri
       WHERE ri.SaleItemID = si.SaleItemID
   ) AS r
   WHERE v.SKU = 'TEE-06-01'
   ORDER BY s.SaleID;
   ```

   Expect two rows: **sold 2 / returned 1** and **sold 1 / returned 1**. The `9` in both rows is the same current stock balance. Do not add it twice.

5. **Close:** “The customer kept six shirts and paid ₱217.28 net. The store has 54 shirts left. The original invoices, reversal receipts and stock movements explain every change.” Open the [requirements checklist](REQUIREMENTS_CHECKLIST.md) for the recorded test results.

## If time is cut to eight minutes

Prepare the customer, product and 10-pack stock beforehand. Spend **1 minute** on Admin setup and the unit preview, **3 minutes** on checkout, invoice A and order B, **2 minutes** on the refund and void, and **2 minutes** on history, stock and reports. Keep both invoice numbers visible. Reserve the SQL query and temporary-customer deletion for questions.

## Panel checklist

| Demonstration | Requirements shown |
|---|---|
| §1 | C# WinForms, login/authentication, dashboard, CRUD, user-friendly interface |
| §2 | Navigation, validation, error handling, functional transactions, SAP Crystal Reports |
| §§3–4 | Search/filtering, reports/summaries, MSSQL integration, database design and relationships |
| §2 — Sales | POS, sales orders, invoices and receipts, customer transactions, discounts and taxes |
| §§3–4 — Sales | Sales returns, refunds, sales history and reports |

**Recovery:** If Crystal does not open, first check Sales History or Returns for the saved transaction. Reopen the document from that row instead of processing it again. If a row is missing, reset filters and check the date range, account and invoice number. Never void A after its partial return.
