# SalesCore requirements checklist

**Assignment: Sales Management System** (project instructions, pages 1–2). Checked on Windows with SQL Server LocalDB on 15 December 2026.

**Verification:** 193 automated tests passed, 0 failed, 0 skipped. The Release UI and Crystal viewer built with 0 warnings and 0 errors. The SQL project built successfully. A fresh database was published from the DACPAC for the workflow check. The two revised refund procedures were applied before running the workflow.

## General requirements — 14/14

| Requirement | Evidence |
|---|---|
| ✅ C# Windows Forms | Built the .NET 8 desktop app and opened its WinForms screens. |
| ✅ MSSQL integration | Published the schema and seed data to LocalDB. The app read 100 products and 500 initial variants. |
| ✅ SAP Crystal Reports | Exported and checked an invoice, refund receipt, void receipt and voided invoice as PDFs through the x64 .NET Framework viewer. |
| ✅ Login and authentication | Authenticated all four demo accounts. Confirmed that the second cashier could not see the first cashier's sales. Authentication and authorization tests passed. |
| ✅ Dashboard | Opened Admin and Cashier dashboards; dashboard count tests passed. |
| ✅ CRUD where applicable | Customer and product/variant tests cover creation, retrieval, updates and deletion restrictions. Posted sales use tracked reversals. |
| ✅ Data validation | Rejected a ₱400 payment for a ₱434.56 sale. Stock stayed at 10 packs. Tests also cover invalid quantities and duplicate records. |
| ✅ Search and filtering | Found a variant by product name and a sale by customer and date. All 15 search procedure tests passed. |
| ✅ Navigation | Opened 17 role-specific screen destinations: 8 Admin, 7 Cashier and 2 Manager. |
| ✅ Functional transactions | Completed POS checkout, an order, a partial return and a void. Verified stock after each step. |
| ✅ Reports or summaries | Generated Sales Summary, Inventory Stock and Inventory Movement in the Admin UI. The voided sale was excluded from the sales report. |
| ✅ Error handling | After the rejected payment, the same cart completed successfully with sufficient tender. Tests cover excess returns and repeat void attempts. |
| ✅ User-friendly interface | Checked role-specific menus, selling-unit descriptions, package contents, peso amounts and transaction labels. Usability is a review judgment. |
| ✅ Database design and relationships | Verified 13 business tables, 19 foreign keys and no violations from `DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS`. |

## Sales requirements — 8/8

The figures below come from the isolated exercise. Transactions used the application's controllers, repositories and stored procedures. Navigation and report generation were exercised in WinForms.

| Requirement | Where to demonstrate | Verified outcome |
|---|---|---|
| ✅ Point of Sale | Cashier → POS | Sold two packs of six at ₱199 per pack. Stock fell from 10 to 8 packs. |
| ✅ Sales orders | Cashier → Sales Orders | Completed a one-pack order by card for ₱222.88. Stock fell to 7. Cancellation is covered by automated tests. |
| ✅ Invoices and receipts | Sales History → Invoice · Crystal; Returns → Receipt · Crystal | `INV-000001` displayed 12 pieces, ₱500 cash and ₱65.44 change. `RET-000001` referenced the original invoice. |
| ✅ Customer transactions | Admin → Customers; Cashier → POS | Created a test customer, linked the sale and order, then found the sale by customer name. |
| ✅ Discounts and taxes | POS → Apply Discount | ₱398 − ₱10 = ₱388. VAT at 12% was ₱46.56. Total: **₱434.56**. |
| ✅ Sales returns | Manager → Sales History → Return / Refund | Returned one pack for wrong size. Stock increased from 7 to 8 packs. |
| ✅ Refunds | Manager → Returns | ₱194 net + ₱23.28 VAT = **₱217.28** refunded. The original sale had ₱217.28 remaining. |
| ✅ Sales history and reports | Manager → Sales History; Admin → Reports | Voided the second sale for ₱222.88. Stock returned to 9 packs. Both sales remained in history, and only the non-voided sale appeared in the sales report. |

## Regression check: split returns

Three ₱100 items with a single ₱10 discount and 12% VAT cost ₱324.80. Refunding each separately previously paid ₱324.81. The database and preview now round the cumulative amount and subtract prior refunds. `SplitReturns_RefundExactlyWhatWasPaidIncludingDiscountAndVat` checks each preview, the exact total, stock restoration and final status.

## Repeat before defense

1. Follow the [setup instructions](../README.md#getting-started). Publish the latest database before starting the tests. Publishing and creating test databases concurrently can cause a LocalDB lock.
2. Run these commands from the repository root:

   ```powershell
   dotnet build SalesManager.CrystalViewer -c Release -warnaserror
   dotnet build SalesManager.UI -c Release -warnaserror
   dotnet test SalesManager.Controller.Tests -c Release
   ```

3. Check that **failed and skipped are both zero**. The integration tests create and remove temporary databases. LocalDB must be running.
4. Use the [quick demo](../README.md#quick-demo) on a demo database. Confirm the Crystal toolbar opens on the presentation PC. If paper output is required, print one test page there. This run verified PDF output only.
