using System.Drawing.Drawing2D;
using System.Globalization;

namespace SmartMarket
{
    public class MainForm : Form
    {
        const decimal TaxRate = 0.14m;

        readonly List<CartItem> cart = new List<CartItem>();
        readonly List<CatTile> tiles = new List<CatTile>();
        TableLayoutPanel flow;
        DataGridView grid;
        Label lblSub, lblTax, lblGrand, lblDate, lblTime;
        BufferedPanel side, header, footer;
        RoundedPanel userPanel;
        System.Windows.Forms.Timer clock;
        int invoiceNo = 1001;

        public MainForm()
        {
            Text = "Smart Market";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Cream;
            Font = Theme.Ui(10);

            var main = BuildMain();
            var sidebar = BuildSidebar();
            Controls.Add(main);
            Controls.Add(sidebar);
            main.BringToFront();

            SelectCategory(Data.Categories[0].Name);
            RefreshCart();
            UpdateClock();
            clock = new System.Windows.Forms.Timer { Interval = 1000 };
            clock.Tick += (s, e) => UpdateClock();
            clock.Start();
        }

        // ================= Sidebar =================
        const int NavTop = 236, NavStep = 62, NavH = 50;

        Control BuildSidebar()
        {
            side = new BufferedPanel { Dock = DockStyle.Left, Width = 210 };
            side.Paint += PaintSidebar;

            var bag = new PictureBox
            {
                Image = Img.Get("bag.png"), SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent, Size = new Size(150, 170)
            };
            side.Controls.Add(bag);
            side.Controls.Add(new PictureBox
            {
                Image = Img.Get("logo.png"), SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent, Bounds = new Rectangle(0, 10, 210, 200)
            });
            side.Resize += (s, e) => bag.Location = new Point(30, Math.Max(NavTop + 4 * NavStep, side.Height - bag.Height - 70));

            string[] names = { "Home", "Sales", "About", "Exit" };
            string[] glyphs = { Theme.Home, Theme.Cart, Theme.Info, Theme.Exit };
            for (int i = 0; i < 4; i++)
            {
                var b = new RoundedButton
                {
                    Text = names[i], Glyph = glyphs[i], LeftAlign = true, Radius = 14,
                    FillColor = i == 0 ? Theme.HomeFill : Color.Transparent,
                    BorderColor = i == 0 ? Color.White : Color.Transparent,
                    Font = Theme.Ui(14, FontStyle.Bold),
                    Bounds = new Rectangle(14, NavTop + i * NavStep, 182, NavH)
                };
                string n = names[i];
                b.Click += (s, e) => OnNav(n);
                side.Controls.Add(b);
            }
            return side;
        }

        void OnNav(string name)
        {
            if (name == "About")
                MessageBox.Show(this, "Smart Market POS\nBuilt with C# Windows Forms.", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (name == "Exit")
            {
                if (MessageBox.Show(this, "Close Smart Market?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    Close();
            }
        }

        void PaintSidebar(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            var rc = side.ClientRectangle;
            if (rc.Height <= 0 || rc.Width <= 0) return;
            using (var br = new LinearGradientBrush(rc, Theme.SideTop, Theme.SideBottom, 90f))
                g.FillRectangle(br, rc);

            int w = side.Width;
            using (var sf = new StringFormat { Alignment = StringAlignment.Center })
            using (var white = new SolidBrush(Color.White))
            using (var gold = new SolidBrush(Theme.Gold))
            {
                var st = g.Save();
                g.TranslateTransform(26, side.Height - 72);
                g.RotateTransform(-8);
                g.DrawString("Fresh Products", Theme.Script(13), gold, 0, 0);
                g.DrawString("Great Prices", Theme.Script(13), gold, 18, 24);
                g.Restore(st);
            }

            using (var pen = new Pen(Color.FromArgb(70, 255, 255, 255), 1))
                for (int i = 1; i <= 2; i++)
                {
                    int y = NavTop + i * NavStep + NavH + 6;
                    g.DrawLine(pen, 26, y, w - 26, y);
                }
        }

        // ================= Main area =================
        Control BuildMain()
        {
            var main = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Cream };

            var body = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Cream, Padding = new Padding(16, 12, 16, 10) };
            var left = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Cream };
            var cartHost = new Panel { Dock = DockStyle.Right, Width = 430, Padding = new Padding(16, 0, 0, 0), BackColor = Theme.Cream };

            // category tiles
            int n = Data.Categories.Length;
            var tl = new TableLayoutPanel
            {
                Dock = DockStyle.Top, Height = Theme.S(128), ColumnCount = n, RowCount = 1,
                BackColor = Theme.Cream, Padding = new Padding(0, 0, 0, 8)
            };
            tl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int i = 0; i < n; i++)
            {
                tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / n));
                var c = Data.Categories[i];
                var t = new CatTile { Text = c.Name, ImageFile = c.Image, Dock = DockStyle.Fill, Margin = new Padding(4, 0, 4, 0) };
                string name = c.Name;
                t.Click += (s, e) => SelectCategory(name);
                tiles.Add(t);
                tl.Controls.Add(t, i, 0);
            }

            flow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, BackColor = Theme.Cream, Padding = new Padding(0, 6, 0, 0) };
            for (int i = 0; i < 4; i++) flow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            left.Controls.Add(flow);
            left.Controls.Add(tl);
            flow.BringToFront();

            cartHost.Controls.Add(BuildCart());
            body.Controls.Add(left);
            body.Controls.Add(cartHost);
            left.BringToFront();

            // header
            header = new BufferedPanel { Dock = DockStyle.Top, Height = Theme.S(104) };
            header.Paint += PaintHeader;
            header.Controls.Add(BuildUserPanel());

            // footer
            footer = new BufferedPanel { Dock = DockStyle.Bottom, Height = 70 };
            footer.Paint += PaintFooter;

            main.Controls.Add(body);
            main.Controls.Add(footer);
            main.Controls.Add(header);
            body.BringToFront();
            return main;
        }

        Control BuildUserPanel()
        {
            userPanel = new RoundedPanel
            {
                Dock = DockStyle.Right, FillColor = Theme.Dark, Radius = 16,
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(18, 6, 24, 6)
            };
            userPanel.SizeChanged += (s, e) => header.Invalidate();

            Label Lbl(string text, Font f, Color c)
            {
                return new Label
                {
                    Text = text, Font = f, ForeColor = c, AutoSize = true, BackColor = Color.Transparent,
                    Anchor = AnchorStyles.Left, Margin = new Padding(0, 2, 8, 2)
                };
            }

            var t = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 4, RowCount = 1, BackColor = Color.Transparent
            };
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int i = 0; i < 4; i++) t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var icon = Lbl(Theme.User, Theme.Icon(24), Color.White);
            icon.Margin = new Padding(0, 0, 12, 0);

            var hello = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Color.Transparent, Anchor = AnchorStyles.Left, Margin = new Padding(0)
            };
            hello.Controls.Add(Lbl("Hello,", Theme.Ui(11), Color.White));
            hello.Controls.Add(Lbl("Admin", Theme.Ui(13, FontStyle.Bold), Theme.Gold));

            var sep = new Panel { Width = 1, Dock = DockStyle.Fill, BackColor = Theme.Line, Margin = new Padding(18, 8, 18, 8) };

            var dt = new TableLayoutPanel
            {
                ColumnCount = 2, RowCount = 2, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent, Anchor = AnchorStyles.Left, Margin = new Padding(0)
            };
            dt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            dt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            lblDate = Lbl("00/00/0000", Theme.Ui(12, FontStyle.Bold), Color.White);
            lblTime = Lbl("00:00 AM", Theme.Ui(12, FontStyle.Bold), Color.White);
            dt.Controls.Add(Lbl(Theme.Calendar, Theme.Icon(13), Color.White), 0, 0);
            dt.Controls.Add(lblDate, 1, 0);
            dt.Controls.Add(Lbl(Theme.Clock, Theme.Icon(13), Color.White), 0, 1);
            dt.Controls.Add(lblTime, 1, 1);

            t.Controls.Add(icon, 0, 0);
            t.Controls.Add(hello, 1, 0);
            t.Controls.Add(sep, 2, 0);
            t.Controls.Add(dt, 3, 0);
            userPanel.Controls.Add(t);
            return userPanel;
        }

        void UpdateClock()
        {
            var now = DateTime.Now;
            lblDate.Text = now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            lblTime.Text = now.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        }

        void PaintHeader(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            var rc = header.ClientRectangle;
            if (rc.Width <= 0 || rc.Height <= 0) return;
            var bg = Img.Get("banner.jpg");
            if (bg != null) g.DrawImage(bg, rc);
            else using (var b = new SolidBrush(Theme.Cream)) g.FillRectangle(b, rc);

            int w = rc.Width - (userPanel != null ? userPanel.Width : 340);
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var tb = new SolidBrush(Theme.Title))
                g.DrawString("Welcome to Smart Market", Theme.Script(34), tb, new RectangleF(0, 0, w, rc.Height - 10), sf);

            using (var pen = new Pen(Theme.Orange, 4) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                float x0 = w * 0.27f, x1 = w * 0.73f, y = rc.Height - 22;
                g.DrawCurve(pen, new[] { new PointF(x0, y + 5), new PointF((x0 + x1) / 2, y - 3), new PointF(x1, y + 2) });
            }
        }

        void PaintFooter(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            var rc = footer.ClientRectangle;
            if (rc.Width <= 0 || rc.Height <= 0) return;
            using (var br = new LinearGradientBrush(rc, Theme.FooterTop, Theme.FooterBottom, 90f))
                g.FillRectangle(br, rc);
            using (var pen = new Pen(Theme.FooterLine, 3))
                g.DrawLine(pen, 0, 1, rc.Width, 1);

            int cx = rc.Width / 2 - 40;
            using (var white = new SolidBrush(Color.White))
                g.DrawString(Theme.Cart, Theme.Icon(34), white, cx - 270, 14);
            using (var gold = new SolidBrush(Theme.Gold))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString("Good Food .. Good Mood !", Theme.Script(26, FontStyle.Bold | FontStyle.Italic), gold, new RectangleF(cx - 200, 0, 520, rc.Height), sf);
            var leaf = Img.Get("leaf.png");
            if (leaf != null) g.DrawImage(leaf, new Rectangle(rc.Width - 120, 8, 54, 54));
        }

        // ================= Cart =================
        Control BuildCart()
        {
            var box = new RoundedPanel
            {
                Dock = DockStyle.Fill, FillColor = Color.White, BorderColor = Theme.Dark,
                BorderWidth = 2, Radius = 8, Padding = new Padding(2)
            };

            var ch = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false, FlowDirection = FlowDirection.LeftToRight,
                BackColor = Theme.Dark, Padding = new Padding(12, 8, 12, 8)
            };
            ch.Controls.Add(new Label { Text = Theme.Cart, Font = Theme.Icon(18), ForeColor = Color.White, AutoSize = true, BackColor = Color.Transparent, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 12, 0) });
            ch.Controls.Add(new Label { Text = "Your Cart", Font = Theme.Ui(14, FontStyle.Bold), ForeColor = Color.FromArgb(255, 236, 170), AutoSize = true, BackColor = Color.Transparent, Anchor = AnchorStyles.Left, Margin = new Padding(0) });

            grid = new DataGridView
            {
                Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, AllowUserToResizeColumns = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 40, CellBorderStyle = DataGridViewCellBorderStyle.Single,
                GridColor = Color.FromArgb(205, 205, 205)
            };
            grid.RowTemplate.Height = 42;
            var hs = grid.ColumnHeadersDefaultCellStyle;
            hs.BackColor = Color.White; hs.ForeColor = Color.Black; hs.Font = Theme.Ui(11, FontStyle.Bold);
            hs.SelectionBackColor = Color.White; hs.SelectionForeColor = Color.Black;
            hs.Alignment = DataGridViewContentAlignment.MiddleCenter;
            var ds = grid.DefaultCellStyle;
            ds.Font = Theme.Ui(11); ds.SelectionBackColor = Theme.Tint; ds.SelectionForeColor = Color.Black;
            ds.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var cName = new DataGridViewTextBoxColumn { Name = "n", HeaderText = "Product", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };
            cName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cName.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            cName.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cName.HeaderCell.Style.Padding = new Padding(6, 0, 0, 0);
            grid.Columns.Add(cName);
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "q", HeaderText = "Qty", Width = 56, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "p", HeaderText = "Price", Width = 68, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "t", HeaderText = "Total", Width = 72, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });
            var cx = new DataGridViewButtonColumn
            {
                Name = "x", HeaderText = "", Text = "X", UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat, Width = 54, AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            cx.DefaultCellStyle.BackColor = Theme.Red; cx.DefaultCellStyle.ForeColor = Color.White;
            cx.DefaultCellStyle.SelectionBackColor = Theme.Red; cx.DefaultCellStyle.SelectionForeColor = Color.White;
            cx.DefaultCellStyle.Font = Theme.Ui(10, FontStyle.Bold);
            grid.Columns.Add(cx);
            grid.CellContentClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < cart.Count && e.ColumnIndex == 4)
                {
                    cart.RemoveAt(e.RowIndex);
                    RefreshCart();
                }
            };

            // summary
            var sum = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom, Height = 204, ColumnCount = 2, RowCount = 4,
                BackColor = Color.FromArgb(246, 244, 238), Padding = new Padding(14, 8, 14, 10)
            };
            sum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            sum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            sum.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            sum.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            sum.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            sum.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label L(string t, Font f, Color c, ContentAlignment a)
            {
                return new Label { Text = t, Font = f, ForeColor = c, TextAlign = a, Dock = DockStyle.Fill, AutoSize = false, BackColor = Color.Transparent, Margin = new Padding(0) };
            }
            var bold12 = Theme.Ui(12, FontStyle.Bold);
            sum.Controls.Add(L("Subtotal:", bold12, Color.FromArgb(30, 30, 30), ContentAlignment.MiddleLeft), 0, 0);
            lblSub = L("", bold12, Theme.Dark, ContentAlignment.MiddleRight);
            sum.Controls.Add(lblSub, 1, 0);
            sum.Controls.Add(L("Tax (14%):", bold12, Color.FromArgb(30, 30, 30), ContentAlignment.MiddleLeft), 0, 1);
            lblTax = L("", bold12, Theme.Dark, ContentAlignment.MiddleRight);
            sum.Controls.Add(lblTax, 1, 1);

            var grand = new RoundedPanel { FillColor = Theme.Orange, Radius = 4, Dock = DockStyle.Fill, Margin = new Padding(0, 6, 0, 6) };
            lblGrand = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = Theme.Ui(15, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, Padding = new Padding(0, 0, 10, 0) };
            var gt = new Label { Text = "Grand Total:", Dock = DockStyle.Left, AutoSize = false, Width = 180, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.Ui(15, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, Padding = new Padding(10, 0, 0, 0) };
            grand.Controls.Add(lblGrand);
            grand.Controls.Add(gt);
            sum.Controls.Add(grand, 0, 2);
            sum.SetColumnSpan(grand, 2);

            var pay = new RoundedButton { Text = "Checkout", Glyph = Theme.Check, Dock = DockStyle.Fill, Margin = new Padding(40, 6, 40, 0), Font = Theme.Ui(17, FontStyle.Bold), Radius = 8 };
            pay.Click += (s, e) => Checkout();
            sum.Controls.Add(pay, 0, 3);
            sum.SetColumnSpan(pay, 2);

            box.Controls.Add(grid);
            box.Controls.Add(ch);
            box.Controls.Add(sum);
            grid.BringToFront();
            return box;
        }

        void AddToCart(Product p, int qty)
        {
            var it = cart.FirstOrDefault(c => c.P == p);
            if (it == null) cart.Add(new CartItem { P = p, Qty = qty });
            else it.Qty += qty;
            RefreshCart();
        }

        void RefreshCart()
        {
            grid.Rows.Clear();
            foreach (var c in cart)
                grid.Rows.Add(c.P.Name, c.Qty, Theme.Num(c.P.Price), Theme.Num(c.Total), null);
            grid.ClearSelection();
            decimal sub = cart.Sum(c => c.Total);
            decimal tax = Math.Round(sub * TaxRate, 2);
            lblSub.Text = Theme.Num(sub) + " EGP";
            lblTax.Text = Theme.Num(tax) + " EGP";
            lblGrand.Text = Theme.Num(sub + tax) + " EGP";
        }

        void Checkout()
        {
            if (cart.Count == 0)
            {
                MessageBox.Show(this, "Your cart is empty.", "Smart Market", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            decimal sub = cart.Sum(c => c.Total);
            decimal tax = Math.Round(sub * TaxRate, 2);
            var snapshot = cart.Select(c => new CartItem { P = c.P, Qty = c.Qty }).ToList();
            using (var f = new InvoiceForm(snapshot, sub, tax, sub + tax, invoiceNo))
            {
                f.StartPosition = FormStartPosition.Manual;
                var wa = Screen.FromControl(this).WorkingArea;
                f.Location = new Point(Math.Max(wa.Left, wa.Right - f.Width - 20), Math.Max(wa.Top, wa.Bottom - f.Height - 20));
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    cart.Clear();
                    RefreshCart();
                    invoiceNo++;
                }
            }
        }

        // ================= Products =================
        void SelectCategory(string name)
        {
            foreach (var t in tiles) t.Selected = t.Text == name;
            var list = Data.Products.Where(x => x.Category == name).ToList();
            int rows = Math.Max(1, (list.Count + 3) / 4);

            flow.SuspendLayout();
            foreach (Control c in flow.Controls.Cast<Control>().ToList())
            {
                flow.Controls.Remove(c);
                c.Dispose();
            }
            flow.RowStyles.Clear();
            flow.RowCount = rows;
            for (int r = 0; r < rows; r++)
                flow.RowStyles.Add(rows <= 2 ? new RowStyle(SizeType.Percent, 100f / rows) : new RowStyle(SizeType.Absolute, 290));
            flow.AutoScroll = rows > 2;
            for (int i = 0; i < list.Count; i++)
                flow.Controls.Add(MakeCard(list[i]), i % 4, i / 4);
            flow.ResumeLayout(true);
        }

        Control MakeCard(Product p)
        {
            var card = new RoundedPanel
            {
                Dock = DockStyle.Fill, FillColor = Color.White, BorderColor = Color.FromArgb(222, 220, 212),
                Radius = 12, Margin = new Padding(6), Padding = new Padding(8, 8, 8, 10)
            };

            var nameFont = Theme.Ui(12, FontStyle.Bold);
            var priceFont = Theme.Ui(14, FontStyle.Bold);
            var btnFont = Theme.Ui(13, FontStyle.Bold);

            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Color.Transparent };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, nameFont.Height + 10));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, priceFont.Height + 10));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Max(Theme.S(38), btnFont.Height + 12)));

            Label Txt(string text, Font f, Color c)
            {
                return new Label
                {
                    Text = text, Font = f, ForeColor = c, Dock = DockStyle.Fill, AutoSize = false, AutoEllipsis = true,
                    TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Margin = new Padding(0)
                };
            }

            var pic = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent, Image = Img.Get(p.Image), Margin = new Padding(0, 0, 0, 4) };
            var name = Txt(p.Name, nameFont, Color.FromArgb(30, 30, 30));
            var price = Txt(Theme.Num(p.Price) + " EGP", priceFont, Theme.Price);

            int qty = 1;
            var lblQty = new Label { Text = "1", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, Font = Theme.Ui(11), Margin = new Padding(0, 2, 0, 2) };
            var minus = new RoundedButton { Text = "\u2212", Dock = DockStyle.Fill, Radius = 6, FillColor = Theme.Mid, Font = btnFont, Margin = new Padding(0, 2, 3, 2) };
            var plus = new RoundedButton { Text = "+", Dock = DockStyle.Fill, Radius = 6, FillColor = Theme.Mid, Font = btnFont, Margin = new Padding(3, 2, 0, 2) };
            var add = new RoundedButton { Text = "Add", Dock = DockStyle.Fill, Radius = 6, FillColor = Theme.Dark, Font = Theme.Ui(11, FontStyle.Bold), Margin = new Padding(6, 2, 0, 2) };

            minus.Click += (s, e) => { if (qty > 1) { qty--; lblQty.Text = qty.ToString(); } };
            plus.Click += (s, e) => { if (qty < 99) { qty++; lblQty.Text = qty.ToString(); } };
            add.Click += (s, e) => { AddToCart(p, qty); qty = 1; lblQty.Text = "1"; };

            var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Color.Transparent, Margin = new Padding(0) };
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(30)));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(38)));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(30)));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            row.Controls.Add(minus, 0, 0);
            row.Controls.Add(lblQty, 1, 0);
            row.Controls.Add(plus, 2, 0);
            row.Controls.Add(add, 3, 0);

            t.Controls.Add(pic, 0, 0);
            t.Controls.Add(name, 0, 1);
            t.Controls.Add(price, 0, 2);
            t.Controls.Add(row, 0, 3);
            card.Controls.Add(t);
            return card;
        }
    }
}
