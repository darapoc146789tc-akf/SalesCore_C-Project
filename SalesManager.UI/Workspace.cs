namespace SalesManager.UI
{
    internal static class Workspace
    {
        internal static void Drawer(Panel drawer, Panel profile, Button[] actions)
        {
            drawer.AutoScroll = true;
            drawer.Width = drawer.LogicalToDeviceUnits(212);
            profile.Height = drawer.LogicalToDeviceUnits(158);
            foreach (Control child in profile.Controls)
            {
                if (child is PictureBox picture)
                {
                    picture.SizeMode = PictureBoxSizeMode.Zoom;
                    picture.SetBounds(0, 8, drawer.Width, profile.Height / 2);
                }
                else if (child is Label label)
                {
                    label.AutoSize = false;
                    label.AutoEllipsis = true;
                    label.Font = new Font("Segoe UI", label.Name == "lblRole" ? 10 : 12, FontStyle.Bold);
                    label.SetBounds(0, profile.Height * (label.Name == "lblRole" ? 76 : 58) / 100,
                        drawer.Width, profile.Height / 5);
                }
            }
            foreach (var button in drawer.Controls.OfType<Button>())
            {
                int i = Array.IndexOf(actions, button);
                button.Visible = i >= 0;
                button.Font = new Font("Segoe UI Semibold", 12);
                button.Padding = new Padding(8, 0, 0, 0);
                int height = drawer.LogicalToDeviceUnits(43);
                button.SetBounds(0, profile.Height + i * height, drawer.Width, height);
            }
        }

        internal static void FormatUnits(DataGridView grid)
        {
            var column = grid.Columns["UnitLabel"] ?? grid.Columns["SellingUnits"];
            if (column == null) return;
            column.MinimumWidth = grid.LogicalToDeviceUnits(122);
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            if (grid.Columns["SKU"] is DataGridViewColumn sku && column.DisplayIndex > sku.DisplayIndex + 1)
                column.DisplayIndex = sku.DisplayIndex + 1;
        }

        internal static void Fit(UserControl screen)
        {
            screen.AutoScroll = true;
            screen.AutoScrollMinSize = screen.LogicalToDeviceUnits(new Size(960, 590));
            foreach (var grid in screen.Controls.OfType<DataGridView>())
            {
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(222, 235, 248);
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(20, 57, 90);
                grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = grid.ColumnHeadersDefaultCellStyle.BackColor;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                grid.BackgroundColor = Color.White;
                grid.GridColor = Color.FromArgb(222, 231, 240);
                grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                grid.RowHeadersVisible = false;
                grid.RowTemplate.Height = screen.LogicalToDeviceUnits(29);
                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 253);
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(22, 97, 158);
                grid.Font = new Font("Segoe UI", 10);
                grid.DataBindingComplete += (_, _) => FormatUnits(grid);
                FormatUnits(grid);
            }
            foreach (Control c in screen.Controls)
            {
                if (c is Button or ComboBox or TextBox or DateTimePicker)
                    c.Font = new Font("Segoe UI", 11, c is Button ? FontStyle.Bold : FontStyle.Regular);
                if (c is Label)
                    c.Font = new Font("Segoe UI", c.Name is "labelTitle" or "lblReportHeader" ? 16 : 11, FontStyle.Bold);
            }
            screen.Resize += (_, _) => Arrange(screen);
            Arrange(screen);
        }

        private static void Arrange(UserControl screen)
        {
            screen.SuspendLayout();
            try
            {
                int D(int value) => screen.LogicalToDeviceUnits(value);
                int gap = D(12);
                int width = Math.Max(screen.ClientSize.Width, screen.AutoScrollMinSize.Width) - 2 * gap;
                int height = Math.Max(screen.ClientSize.Height, screen.AutoScrollMinSize.Height) - gap;
                int top = gap;
                void Place(Control c, int x, int y, int w, int h) =>
                    c.SetBounds(x + screen.AutoScrollPosition.X, y + screen.AutoScrollPosition.Y, w, h);
                void Row(int h, params string[] names)
                {
                    int cell = (width + gap) / names.Length;
                    for (int i = 0; i < names.Length; i++)
                        if (screen.Controls[names[i]] is Control c)
                            Place(c, gap + i * cell, top, cell - gap, D(h));
                    top += D(h + 5);
                }
                void Grid(int h)
                {
                    var grid = screen.Controls.OfType<DataGridView>().OrderBy(g => g.Top).First();
                    Place(grid, gap, top, width, h);
                    top += h + gap;
                }
                void Actions(params Button[] buttons)
                {
                    int x = gap;
                    foreach (var b in buttons)
                    {
                        Place(b, x, top, D(180), D(38));
                        x += D(190);
                    }
                    top += D(46);
                }
                var buttons = screen.Controls.OfType<Button>().OrderBy(b => b.Left).ToArray();
                var grids = screen.Controls.OfType<DataGridView>().OrderBy(g => g.Top).ToArray();
                switch (screen)
                {
                    case SalesHistoryControls:
                    case SalesReturnsControls:
                    case SalesOrdersControls:
                    case CustomerManagementControls:
                        Row(34, "labelTitle", "lblStatus", screen is SalesHistoryControls ? "lblRefunds" :
                            screen is SalesOrdersControls ? "lblPending" : "lblSummary");
                        if (screen is SalesOrdersControls)
                        {
                            Row(21, "labelSearch", "labelStatus", "", "");
                            Row(34, "txtSearch", "cmbStatus", "btnSearch", "btnRefresh");
                        }
                        else if (screen is CustomerManagementControls)
                        {
                            Row(21, "label1", "label2", "", "", "");
                            Row(34, "txtSearch", "cmbFilter", "btnSearch", "btnClear", "btnRefresh");
                        }
                        else
                        {
                            Row(21, "labelFrom", "labelTo", "labelSearch", screen is SalesHistoryControls ? "labelStatusFilter" : "labelMethodFilter", "", "");
                            Row(34, "dtpFromDate", "dtpToDate", "txtSearch", screen is SalesHistoryControls ? "cmbStatusFilter" : "cmbMethodFilter", "btnSearch", "btnRefresh");
                        }
                        top += D(4);
                        Grid(height - top - D(50));
                        Actions(buttons.Where(b => b.Name is not ("btnSearch" or "btnRefresh" or "btnClear"))
                            .OrderByDescending(b => b.Name == "btnCrystalReport").ToArray());
                        break;
                    case ProductListingControls:
                    case InventoryManagementControls:
                    case ProductMaintenanceControls:
                        if (screen is ProductListingControls)
                        {
                            Row(22, "label1", "label2", "", "", "");
                            Row(34, "txtSearch", "cmbFilter", "btnSearch", "btnClear", "btnRefresh");
                            Grid(height - top);
                            break;
                        }
                        Row(22, "label1", "label2", "", "");
                        Row(34, "txtSearch", "cmbFilter", "btnSearch", "btnClear");
                        Row(26, "label3");
                        Grid((height - top - D(130)) / 2);
                        if (screen is InventoryManagementControls)
                            Row(36, "btnAdjustStock", "btnRefresh", "", "");
                        else
                            Row(36, "btnAddProduct", "btnEditProduct", "btnDeleteProduct", "btnRefresh");
                        if (screen is ProductMaintenanceControls)
                        {
                            var heading = (Label)screen.Controls["label4"]!;
                            heading.AutoSize = false;
                            heading.AutoEllipsis = true;
                            heading.TextAlign = ContentAlignment.MiddleLeft;
                            int buttonWidth = D(145);
                            Place(heading, gap, top, width - 3 * (buttonWidth + gap), D(36));
                            int left = gap + width - 3 * buttonWidth - 2 * gap;
                            foreach (var name in new[] { "btnAddVariant", "btnEditVariant", "btnDeleteVariant" })
                            {
                                Place(screen.Controls[name]!, left, top, buttonWidth, D(36));
                                left += buttonWidth + gap;
                            }
                            top += D(44);
                        }
                        else Row(26, "label4");
                        Place(grids[1], gap, top, width, height - top);
                        break;
                    case PointOfSalesControls:
                        int side = D(296);
                        int x = width + gap - side;
                        width -= side + gap;
                        Row(24, "label1", "label2", "", "");
                        Row(34, "txtSearch", "cmbFilter", "btnSearch", "btnClear");
                        Row(32, "labelCustomer", "cmbCustomer");
                        var customer = screen.Controls["cmbCustomer"]!;
                        Place(customer, gap + D(100), top - D(37), width - D(100), D(32));
                        Row(23, "label3");
                        Grid((height - top - D(118)) / 2);
                        Row(36, "btnAddItem", "btnRefresh", "", "");
                        Row(24, "label4");
                        Place(grids[1], gap, top, width, height - top - D(48));
                        top = height - D(36);
                        Row(36, "btnApplyDiscount", "btnUpdateQuantity", "btnRemoveItem");
                        var summary = screen.Controls["panel1"]!;
                        Place(summary, x, gap, side, height - gap - D(46));
                        Place(screen.Controls["btnCrystalReport"]!, x, height - D(36), side, D(36));
                        Checkout(summary);
                        break;
                    default:
                        if (screen is ReportsManagementControls)
                        {
                            Row(25, "label1");
                            Row(22, "label11", "label6", "label3", "label8", "label9");
                            Row(34, "cmbReportType", "cmbProcessedBy", "cmbReportPeriod", "dtpFromDate", "dtpToDate");
                            Row(35, "btnGenerate", "btnResetFilters", "btnExportExcel", "btnPrintReport");
                            Row(36, "lblReportHeader");
                        }
                        Row(118, "panel2", "panel1", "panel3");
                        foreach (var card in screen.Controls.OfType<Panel>())
                        {
                            int y = D(6);
                            foreach (var label in card.Controls.OfType<Label>().OrderBy(l => l.Top).ToList())
                            {
                                if (label.Text.StartsWith("_")) { label.Visible = false; continue; }
                                label.AutoSize = false;
                                label.TextAlign = ContentAlignment.MiddleCenter;
                                label.SetBounds(0, y, card.Width, D(34));
                                int fontSize = y == D(6) ? 12 : y == D(6) + D(35) ? 16 : 10;
                                if (label.Font.Size != fontSize) label.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                                y += D(35);
                            }
                        }
                        if (screen is ReportsManagementControls) Grid(height - top);
                        else
                        {
                            Row(26, "label13");
                            Grid((height - top - D(48)) / 2);
                            Row(26, "label14");
                            Place(grids[1], gap, top, width, height - top);
                        }
                        break;
                }
            }
            finally { screen.ResumeLayout(); }
        }

        private static void Checkout(Control panel)
        {
            int step = Math.Min(panel.Height / 18, panel.LogicalToDeviceUnits(40));
            int y = 6;
            foreach (string row in new[] { "label5", "label10 lblCurrentCashierName", "label14 lblDate",
                "label16 lblTime", "label6 lblTotalItems", "label7 lblSubtotal", "label9 lblDiscount",
                "labelTax lblTax", "label15 lblPayment", "label23 lblChange", "label12 lblGrandTotal",
                "labelMethod", "cmbPaymentMethod", "btnApplyPayment", "btnFinalizeSale" })
            {
                string[] names = row.Split(' ');
                int h = names.Length == 1 && names[0].StartsWith("btn") ? step * 3 / 2 : step;
                for (int i = 0; i < names.Length; i++)
                {
                    Control c = panel.Controls[names[i]]!;
                    int fontSize = names.Length == 1 || i == 1 && row.Contains("GrandTotal") ? 12 : 10;
                    if (c.Font.Size != fontSize) c.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                    c.AutoSize = false;
                    int split = panel.Width * 2 / 5;
                    int x = i == 0 ? 10 : split;
                    c.SetBounds(x, y, names.Length == 2 && i == 0 ? split - 10 : panel.Width - x - 10, h - 2);
                }
                y += h;
            }
            foreach (string name in new[] { "label8", "label13", "label11" }) panel.Controls[name]!.Visible = false;
        }
    }
}
