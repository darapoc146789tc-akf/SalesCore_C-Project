using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace SalesManager.UI
{
    /// <summary>
    /// The branded header strip shown above the admin and cashier navigation forms.
    /// It paints the diagonal blue accent, the two-tone title, and window controls.
    /// </summary>
    internal sealed class DashboardTitleBar : Control
    {
        private const int MinimizeButton = 0;
        private const int MaximizeButton = 1;
        private const int CloseButton = 2;

        private int _hovered = -1;
        private int _pressed = -1;

        public event EventHandler? CloseClicked;

        public DashboardTitleBar()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);

            Dock = DockStyle.Top;
            Height = 64;
            BackColor = Color.FromArgb(3, 12, 42);
            Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point);
        }

        private Form? HostForm => FindForm();

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            Rectangle bounds = ClientRectangle;

            using (LinearGradientBrush background = new LinearGradientBrush(
                bounds,
                Color.FromArgb(2, 9, 30),
                Color.FromArgb(8, 48, 108),
                0f))
            {
                ColorBlend blend = new ColorBlend
                {
                    Colors = new[]
                    {
                        Color.FromArgb(2, 9, 30),
                        Color.FromArgb(5, 31, 72),
                        Color.FromArgb(9, 54, 122),
                        Color.FromArgb(4, 20, 52)
                    },
                    Positions = new[] { 0f, 0.35f, 0.62f, 1f }
                };
                background.InterpolationColors = blend;
                g.FillRectangle(background, bounds);
            }

            Rectangle glowBounds = new Rectangle((int)(bounds.Width * 0.58f), 0, (int)(bounds.Width * 0.42f), bounds.Height);
            using (LinearGradientBrush rightGlow = new LinearGradientBrush(
                glowBounds,
                Color.FromArgb(0, 40, 150, 250),
                Color.FromArgb(48, 26, 130, 235),
                0f))
            {
                g.FillRectangle(rightGlow, glowBounds);
            }

            DrawDiagonalAccents(g, bounds);
            DrawHomeGlyph(g, 35f, (bounds.Height - 24f) / 2f);
            DrawTitle(g, bounds);

            using (Pen topLight = new Pen(Color.FromArgb(26, 255, 255, 255), 1f))
            {
                g.DrawLine(topLight, 0f, 0.5f, bounds.Width, 0.5f);
            }

            bool maximized = HostForm?.WindowState == FormWindowState.Maximized;
            DrawWindowButton(g, ButtonBounds(bounds, MinimizeButton), MinimizeButton, maximized);
            DrawWindowButton(g, ButtonBounds(bounds, MaximizeButton), MaximizeButton, maximized);
            DrawWindowButton(g, ButtonBounds(bounds, CloseButton), CloseButton, maximized);

            using (LinearGradientBrush accent = new LinearGradientBrush(
                new Rectangle(0, bounds.Height - 3, bounds.Width, 3),
                Color.FromArgb(120, 36, 200, 255),
                Color.FromArgb(6, 26, 76),
                0f))
            {
                g.FillRectangle(accent, 0, bounds.Height - 3, bounds.Width, 3);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int hit = HitTest(e.Location);
            if (hit != _hovered)
            {
                _hovered = hit;
                Cursor = hit >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }

            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (_hovered != -1)
            {
                _hovered = -1;
                Cursor = Cursors.Default;
                Invalidate();
            }

            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                int hit = HitTest(e.Location);
                if (hit >= 0)
                {
                    _pressed = hit;
                    Invalidate();
                }
                else if (HostForm is Form form && form.WindowState == FormWindowState.Normal)
                {
                    ReleaseCapture();
                    SendMessage(form.Handle, 0xA1, (IntPtr)0x2, IntPtr.Zero);
                }
            }

            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (_pressed >= 0)
            {
                int pressed = _pressed;
                int hit = HitTest(e.Location);
                _pressed = -1;
                Invalidate();

                if (hit == pressed)
                {
                    switch (pressed)
                    {
                        case MinimizeButton:
                            MinimizeHost();
                            break;
                        case MaximizeButton:
                            ToggleMaximize();
                            break;
                        case CloseButton:
                            CloseHost();
                            break;
                    }
                }
            }

            base.OnMouseUp(e);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && HitTest(e.Location) < 0)
            {
                ToggleMaximize();
            }

            base.OnMouseDoubleClick(e);
        }

        private void MinimizeHost()
        {
            if (HostForm is Form form)
            {
                form.WindowState = FormWindowState.Minimized;
            }
        }

        private void ToggleMaximize()
        {
            if (HostForm is not Form form)
            {
                return;
            }

            if (form.WindowState == FormWindowState.Maximized)
            {
                form.WindowState = FormWindowState.Normal;

                Rectangle area = Screen.FromControl(form).WorkingArea;
                form.Size = new Size((int)(area.Width * 0.86), (int)(area.Height * 0.86));
                form.Location = new Point(
                    area.Left + (area.Width - form.Width) / 2,
                    area.Top + (area.Height - form.Height) / 2);
            }
            else
            {
                form.WindowState = FormWindowState.Maximized;
            }

            Invalidate();
        }

        private void CloseHost()
        {
            if (CloseClicked is not null)
            {
                CloseClicked(this, EventArgs.Empty);
            }
            else
            {
                HostForm?.Close();
            }
        }

        private int HitTest(Point point)
        {
            Rectangle bounds = ClientRectangle;
            if (ButtonBounds(bounds, CloseButton).Contains(point))
            {
                return CloseButton;
            }

            if (ButtonBounds(bounds, MaximizeButton).Contains(point))
            {
                return MaximizeButton;
            }

            if (ButtonBounds(bounds, MinimizeButton).Contains(point))
            {
                return MinimizeButton;
            }

            return -1;
        }

        private static Rectangle ButtonBounds(Rectangle bounds, int button)
        {
            int top = (bounds.Height - 36) / 2;
            int rightOffset = button switch
            {
                CloseButton => 50,
                MaximizeButton => 96,
                _ => 142
            };

            return new Rectangle(bounds.Width - rightOffset, top, 42, 36);
        }

        private void DrawWindowButton(Graphics g, Rectangle rect, int button, bool maximized)
        {
            bool hovered = _hovered == button;
            bool pressed = _pressed == button;

            if (hovered || pressed)
            {
                Color fill = button == CloseButton
                    ? (pressed ? Color.FromArgb(230, 196, 18, 28) : Color.FromArgb(215, 232, 17, 35))
                    : Color.FromArgb(pressed ? 52 : 30, 255, 255, 255);

                using GraphicsPath path = RoundedRectangle(rect, 6f);
                using SolidBrush brush = new SolidBrush(fill);
                g.FillPath(brush, path);
            }

            using Pen pen = new Pen(Color.FromArgb(238, 255, 255, 255), 1.6f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            float cx = rect.Left + rect.Width / 2f;
            float cy = rect.Top + rect.Height / 2f;

            if (button == MinimizeButton)
            {
                g.DrawLine(pen, cx - 6f, cy, cx + 6f, cy);
            }
            else if (button == MaximizeButton)
            {
                if (maximized)
                {
                    g.DrawRectangle(pen, cx - 5f, cy - 5f, 10f, 10f);
                    g.DrawLine(pen, cx + 1f, cy - 8f, cx + 8f, cy - 8f);
                    g.DrawLine(pen, cx + 8f, cy - 8f, cx + 8f, cy - 1f);
                }
                else
                {
                    g.DrawRectangle(pen, cx - 6f, cy - 6f, 12f, 12f);
                }
            }
            else
            {
                g.DrawLine(pen, cx - 5.5f, cy - 5.5f, cx + 5.5f, cy + 5.5f);
                g.DrawLine(pen, cx + 5.5f, cy - 5.5f, cx - 5.5f, cy + 5.5f);
            }
        }

        private void DrawTitle(Graphics g, Rectangle bounds)
        {
            const string whitePart = "SalesCore ";
            const string cyanPart = "Dashboard";

            StringFormat format = StringFormat.GenericTypographic;
            SizeF whiteSize = g.MeasureString(whitePart, Font, int.MaxValue, format);
            whiteSize.Width += 6;

            float x = 78f;
            float y = (bounds.Height - Font.GetHeight(g)) / 2f - 1f;

            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(115, 0, 4, 16)))
            {
                g.DrawString(whitePart, Font, shadow, x + 1f, y + 1f, format);
                g.DrawString(cyanPart, Font, shadow, x + whiteSize.Width + 1f, y + 1f, format);
            }

            using (SolidBrush white = new SolidBrush(Color.FromArgb(248, 251, 255)))
            {
                g.DrawString(whitePart, Font, white, x, y, format);
            }

            SizeF cyanSize = g.MeasureString(cyanPart, Font, int.MaxValue, format);
            using (LinearGradientBrush cyan = new LinearGradientBrush(
                new RectangleF(x + whiteSize.Width, y, cyanSize.Width + 2f, Font.GetHeight(g)),
                Color.FromArgb(120, 237, 255),
                Color.FromArgb(32, 162, 244),
                90f))
            {
                g.DrawString(cyanPart, Font, cyan, x + whiteSize.Width, y, format);
            }
        }

        private static void DrawDiagonalAccents(Graphics g, Rectangle bounds)
        {
            float height = bounds.Height;

            DrawStreak(g, 10f, 26f, height, Color.FromArgb(205, 8, 74, 158));
            DrawStreak(g, 40f, 15f, height, Color.FromArgb(230, 18, 118, 226));
            DrawStreak(g, 62f, 9f, height, Color.FromArgb(235, 78, 199, 255));
            DrawStreak(g, 78f, 4f, height, Color.FromArgb(215, 186, 240, 255));

            DrawBand(g, bounds, 0.50f, 0.60f, 30);
            DrawBand(g, bounds, 0.66f, 0.70f, 22);
            DrawBand(g, bounds, 0.84f, 0.86f, 16);

            using Pen edge = new Pen(Color.FromArgb(36, 140, 224, 255), 1.4f);
            g.DrawLine(
                edge,
                bounds.Width * 0.50f, 0f,
                bounds.Width * 0.50f - height * 0.30f, height);
        }

        private static void DrawBand(Graphics g, Rectangle bounds, float topStart, float topEnd, int alpha)
        {
            float height = bounds.Height;
            float shift = height * 0.30f;

            PointF[] points =
            {
                new PointF(bounds.Width * topStart, 0f),
                new PointF(bounds.Width * topEnd, 0f),
                new PointF(bounds.Width * topEnd - shift, height),
                new PointF(bounds.Width * topStart - shift, height)
            };

            using SolidBrush brush = new SolidBrush(Color.FromArgb(alpha, 70, 176, 255));
            g.FillPolygon(brush, points);
        }

        private static void DrawStreak(Graphics g, float x, float width, float height, Color color)
        {
            float slant = 28f;
            PointF[] points =
            {
                new PointF(x, 0f),
                new PointF(x + width, 0f),
                new PointF(x + width - slant, height),
                new PointF(x - slant, height)
            };

            using SolidBrush brush = new SolidBrush(color);
            g.FillPolygon(brush, points);
        }

        private static void DrawHomeGlyph(Graphics g, float x, float y)
        {
            using GraphicsPath house = new GraphicsPath(FillMode.Alternate);
            house.AddPolygon(new[]
            {
                new PointF(x + 12f, y),
                new PointF(x + 24f, y + 10.5f),
                new PointF(x + 24f, y + 24f),
                new PointF(x, y + 24f),
                new PointF(x, y + 10.5f)
            });
            house.AddRectangle(new RectangleF(x + 8.5f, y + 14f, 7.5f, 10f));

            using SolidBrush white = new SolidBrush(Color.FromArgb(246, 250, 255));
            g.FillPath(white, house);
        }

        private static GraphicsPath RoundedRectangle(Rectangle rect, float radius)
        {
            float diameter = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180f, 90f);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270f, 90f);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    }
}
