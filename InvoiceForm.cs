using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;

namespace SmartMarket
{
    class InvoiceForm : Form
    {
        readonly List<CartItem> items;
        readonly decimal sub, tax, total;
        readonly int no;
        readonly DateTime date = DateTime.Now;

        public InvoiceForm(List<CartItem> items, decimal sub, decimal tax, decimal total, int no)
        {
            this.items = items; this.sub = sub; this.tax = tax; this.total = total; this.no = no;

            Text = "Invoice";
            ClientSize = new Size(430, 560);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            BackColor = Color.White;
            Font = Theme.Ui(10);

            // header
            var head = new BufferedPanel { Dock = DockStyle.Top, Height = 92, BackColor = Color.White };
            head.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                using (var dg = new SolidBrush(Theme.Dark))
                {
                    g.DrawString(Theme.Cart, Theme.Icon(34), dg, new RectangleF(24, 20, 60, 50));
                    g.DrawString("Smart Market", Theme.Script(22), dg, new RectangleF(100, 4, 320, 40));
                }
                g.DrawString("Thank you for shopping with us !", Theme.Script(11, FontStyle.Bold | FontStyle.Italic), Brushes.Black, new RectangleF(100, 48, 320, 26));
                using (var pen = new Pen(Color.Black, 1) { DashStyle = DashStyle.Dash })
                    g.DrawLine(pen, 10, head.Height - 4, head.Width - 10, head.Height - 4);
            };

            // invoice no + date
            var info = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.White };
            var lblNo = new Label { Text = "Invoice No:  #" + no, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.Ui(10, FontStyle.Bold), Padding = new Padding(12, 0, 0, 0) };
            var lblDate = new Label { Text = "Date: " + date.ToString("dd/MM/yyyy  hh:mm tt", CultureInfo.InvariantCulture), Dock = DockStyle.Right, AutoSize = false, Width = 220, TextAlign = ContentAlignment.MiddleRight, Font = Theme.Ui(10, FontStyle.Bold), Padding = new Padding(0, 0, 12, 0) };
            info.Controls.Add(lblNo);
            info.Controls.Add(lblDate);

            // table
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, AllowUserToAddRows = false, AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false, ReadOnly = true, EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 30, CellBorderStyle = DataGridViewCellBorderStyle.Single,
                GridColor = Color.FromArgb(150, 150, 150), SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            grid.RowTemplate.Height = 26;
            var hs = grid.ColumnHeadersDefaultCellStyle;
            hs.BackColor = Color.White; hs.ForeColor = Color.Black; hs.Font = Theme.Ui(10, FontStyle.Bold);
            hs.SelectionBackColor = Color.White; hs.SelectionForeColor = Color.Black;
            hs.Alignment = DataGridViewContentAlignment.MiddleCenter;
            var ds = grid.DefaultCellStyle;
            ds.Font = Theme.Ui(10); ds.SelectionBackColor = Color.White; ds.SelectionForeColor = Color.Black;
            ds.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var c0 = new DataGridViewTextBoxColumn { HeaderText = "Product", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };
            c0.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            c0.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.Columns.Add(c0);
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Qty", Width = 70, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Price", Width = 80, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", Width = 80, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });
            foreach (var i in items) grid.Rows.Add(i.P.Name, i.Qty, Theme.Num(i.P.Price), Theme.Num(i.Total));
            grid.ClearSelection();

            // totals
            var sum = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 96, ColumnCount = 3, RowCount = 3, Padding = new Padding(10, 6, 14, 4), BackColor = Color.White };
            sum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            sum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27));
            sum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            sum.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            sum.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            sum.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            Label Cell(string t, ContentAlignment a, bool bold, Color bg)
            {
                return new Label { Text = t, Dock = DockStyle.Fill, AutoSize = false, TextAlign = a, Margin = new Padding(0), BackColor = bg, Font = Theme.Ui(bold ? 11 : 10, bold ? FontStyle.Bold : FontStyle.Regular) };
            }
            var none = Color.Transparent;
            var hl = Theme.Highlight;
            sum.Controls.Add(Cell("Subtotal:", ContentAlignment.MiddleRight, false, none), 1, 0);
            sum.Controls.Add(Cell(Theme.Num(sub) + " EGP", ContentAlignment.MiddleRight, false, none), 2, 0);
            sum.Controls.Add(Cell("Tax (14%):", ContentAlignment.MiddleRight, false, none), 1, 1);
            sum.Controls.Add(Cell(Theme.Num(tax) + " EGP", ContentAlignment.MiddleRight, false, none), 2, 1);
            sum.Controls.Add(Cell("Total:", ContentAlignment.MiddleRight, true, hl), 1, 2);
            sum.Controls.Add(Cell(Theme.Num(total) + " EGP", ContentAlignment.MiddleRight, true, hl), 2, 2);

            // buttons
            var bar = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 64, ColumnCount = 2, RowCount = 1, BackColor = Color.White, Padding = new Padding(8, 6, 8, 8) };
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var btnPrint = new RoundedButton { Text = "Print Invoice", Glyph = Theme.Print, Dock = DockStyle.Fill, Margin = new Padding(4), FillColor = Theme.Mid, Font = Theme.Ui(11, FontStyle.Bold), Radius = 6 };
            var btnNew = new RoundedButton { Text = "New Sale", Dock = DockStyle.Fill, Margin = new Padding(4), FillColor = Color.FromArgb(225, 225, 225), TextColor = Color.Black, Font = Theme.Ui(11, FontStyle.Bold), Radius = 6 };
            btnPrint.Click += (s, e) => PrintInvoice();
            btnNew.Click += (s, e) => DialogResult = DialogResult.OK;
            bar.Controls.Add(btnPrint, 0, 0);
            bar.Controls.Add(btnNew, 1, 0);

            Controls.Add(grid);
            Controls.Add(info);
            Controls.Add(head);
            Controls.Add(sum);
            Controls.Add(bar);
            grid.BringToFront();
        }

        void PrintInvoice()
        {
            var doc = new PrintDocument { DocumentName = "Invoice " + no };
            doc.PrintPage += DrawPage;
            using (var pv = new PrintPreviewDialog { Document = doc, Width = 900, Height = 800 })
                pv.ShowDialog(this);
        }

        void DrawPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            var m = e.MarginBounds;
            float y = m.Top;
            var f = Theme.Ui(11);
            var fb = Theme.Ui(11, FontStyle.Bold);
            var center = new StringFormat { Alignment = StringAlignment.Center };
            var right = new StringFormat { Alignment = StringAlignment.Far };

            void Row(string a, string b, string c, string d, Font font)
            {
                g.DrawString(a, font, Brushes.Black, new RectangleF(m.Left, y, m.Width * 0.46f, 24));
                g.DrawString(b, font, Brushes.Black, new RectangleF(m.Left + m.Width * 0.46f, y, m.Width * 0.16f, 24), center);
                g.DrawString(c, font, Brushes.Black, new RectangleF(m.Left + m.Width * 0.62f, y, m.Width * 0.18f, 24), center);
                g.DrawString(d, font, Brushes.Black, new RectangleF(m.Left + m.Width * 0.80f, y, m.Width * 0.20f, 24), right);
                y += 26;
            }

            using (var tb = new SolidBrush(Theme.Dark)) g.DrawString("Smart Market", Theme.Script(26), tb, new RectangleF(m.Left, y, m.Width, 50), center);
            y += 52;
            g.DrawString("Thank you for shopping with us !", Theme.Script(11), Brushes.Black, new RectangleF(m.Left, y, m.Width, 26), center); y += 36;
            g.DrawString("Invoice No: #" + no, fb, Brushes.Black, m.Left, y);
            g.DrawString("Date: " + date.ToString("dd/MM/yyyy  hh:mm tt", CultureInfo.InvariantCulture), f, Brushes.Black, new RectangleF(m.Left, y, m.Width, 24), right);
            y += 34;
            g.DrawLine(Pens.Black, m.Left, y, m.Right, y); y += 6;
            Row("Product", "Qty", "Price", "Total", fb);
            g.DrawLine(Pens.Gray, m.Left, y, m.Right, y); y += 6;
            foreach (var i in items) Row(i.P.Name, i.Qty.ToString(), Theme.Num(i.P.Price), Theme.Num(i.Total), f);
            y += 6;
            g.DrawLine(Pens.Black, m.Left, y, m.Right, y); y += 10;

            var line = new RectangleF(m.Left, 0, m.Width, 24);
            line.Y = y; g.DrawString("Subtotal: " + Theme.Num(sub) + " EGP", f, Brushes.Black, line, right); y += 26;
            line.Y = y; g.DrawString("Tax (14%): " + Theme.Num(tax) + " EGP", f, Brushes.Black, line, right); y += 26;
            line.Y = y; g.DrawString("Total: " + Theme.Num(total) + " EGP", Theme.Ui(13, FontStyle.Bold), Brushes.Black, line, right);
        }
    }
}
