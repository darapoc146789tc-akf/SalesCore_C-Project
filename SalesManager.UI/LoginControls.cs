using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace SalesManager.UI
{
    internal static class LoginStyle
    {
        public static readonly Color Navy = Color.FromArgb(3, 12, 42);
        public static readonly Color NavyBlue = Color.FromArgb(7, 52, 128);
        public static readonly Color Accent = Color.FromArgb(0, 168, 255);
        public static readonly Color AccentSoft = Color.FromArgb(67, 190, 255);
        public static readonly Color Heading = Color.FromArgb(10, 74, 158);
        public static readonly Color Ink = Color.FromArgb(31, 42, 68);
        public static readonly Color Border = Color.FromArgb(216, 227, 243);

        public static GraphicsPath RoundedRectangle(RectangleF rect, float radius)
        {
            float diameter = radius * 2f;
            diameter = Math.Min(diameter, Math.Min(rect.Width, rect.Height));

            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180f, 90f);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270f, 90f);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90f, 90f);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Paints the complete login backdrop: the light gradient canvas, the deep-blue
    /// brand area with its curved edge, and the soft blue waves.
    /// </summary>
    internal sealed class LoginBackgroundPanel : Panel
    {
        public LoginBackgroundPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.FromArgb(250, 252, 255);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle bounds = ClientRectangle;

            using (LinearGradientBrush canvas = new LinearGradientBrush(
                bounds,
                Color.FromArgb(253, 255, 255),
                Color.FromArgb(229, 243, 255),
                90f))
            {
                g.FillRectangle(canvas, bounds);
            }

            DrawSoftWaves(g, bounds);

            using GraphicsPath darkArea = BuildDarkArea();
            using GraphicsPath edge = BuildEdgeCurve();
            using GraphicsPath bandCurve = BuildBandCurve();

            using (GraphicsPath glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(
                    bounds.Width * 0.02f,
                    bounds.Height * 0.30f,
                    bounds.Width * 0.46f,
                    bounds.Height * 0.66f);

                using PathGradientBrush glow = new PathGradientBrush(glowPath)
                {
                    CenterColor = Color.FromArgb(58, 18, 110, 225),
                    SurroundColors = new[] { Color.FromArgb(0, 8, 36, 100) }
                };

                GraphicsState state = g.Save();
                g.SetClip(darkArea);
                g.FillPath(glow, glowPath);
                g.Restore(state);
            }

            using (LinearGradientBrush darkFill = new LinearGradientBrush(
                new RectangleF(0, 0, bounds.Width * 0.56f, bounds.Height),
                LoginStyle.Navy,
                LoginStyle.NavyBlue,
                30f))
            {
                g.FillPath(darkFill, darkArea);
            }

            GraphicsState shelfState = g.Save();
            g.SetClip(darkArea);
            DrawShelves(g, bounds);
            g.Restore(shelfState);

            using (Pen softBand = new Pen(Color.FromArgb(58, 54, 176, 255), 54f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                g.DrawPath(softBand, bandCurve);
            }

            using (Pen midBand = new Pen(Color.FromArgb(105, 82, 204, 255), 22f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                g.DrawPath(midBand, bandCurve);
            }

            using (Pen halo = new Pen(Color.FromArgb(28, 32, 158, 255), 42f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                g.DrawPath(halo, edge);
            }

            using (Pen band = new Pen(Color.FromArgb(205, 43, 181, 255), 13f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                g.DrawPath(band, edge);
            }

            using (Pen highlight = new Pen(Color.FromArgb(220, 189, 239, 255), 3f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                g.DrawPath(highlight, edge);
            }
        }

        private GraphicsPath BuildDarkArea()
        {
            float w = Width;
            float h = Height;

            PointF p0 = new PointF(w * 0.470f, 0f);
            PointF p1 = new PointF(w * 0.497f, h * 0.28f);
            PointF p2 = new PointF(w * 0.475f, h * 0.55f);
            PointF p3 = new PointF(w * 0.490f, h * 0.76f);
            PointF p4 = new PointF(w * 0.455f, h);

            GraphicsPath path = new GraphicsPath();
            path.AddLine(0f, 0f, p0.X, p0.Y);
            path.AddBezier(p0, new PointF(w * 0.495f, h * 0.10f), new PointF(w * 0.503f, h * 0.18f), p1);
            path.AddBezier(p1, new PointF(w * 0.492f, h * 0.38f), new PointF(w * 0.466f, h * 0.46f), p2);
            path.AddBezier(p2, new PointF(w * 0.483f, h * 0.64f), new PointF(w * 0.502f, h * 0.68f), p3);
            path.AddBezier(p3, new PointF(w * 0.478f, h * 0.86f), new PointF(w * 0.467f, h * 0.94f), p4);
            path.AddLine(p4.X, p4.Y, 0f, h);
            path.CloseFigure();
            return path;
        }

        private GraphicsPath BuildEdgeCurve()
        {
            float w = Width;
            float h = Height;

            PointF p0 = new PointF(w * 0.470f, 0f);
            PointF p1 = new PointF(w * 0.497f, h * 0.28f);
            PointF p2 = new PointF(w * 0.475f, h * 0.55f);
            PointF p3 = new PointF(w * 0.490f, h * 0.76f);
            PointF p4 = new PointF(w * 0.455f, h);

            GraphicsPath path = new GraphicsPath();
            path.AddBezier(p0, new PointF(w * 0.495f, h * 0.10f), new PointF(w * 0.503f, h * 0.18f), p1);
            path.AddBezier(p1, new PointF(w * 0.492f, h * 0.38f), new PointF(w * 0.466f, h * 0.46f), p2);
            path.AddBezier(p2, new PointF(w * 0.483f, h * 0.64f), new PointF(w * 0.502f, h * 0.68f), p3);
            path.AddBezier(p3, new PointF(w * 0.478f, h * 0.86f), new PointF(w * 0.467f, h * 0.94f), p4);
            return path;
        }

        private GraphicsPath BuildBandCurve()
        {
            GraphicsPath path = BuildEdgeCurve();
            using Matrix offset = new Matrix();
            offset.Translate(22f, 0f);
            path.Transform(offset);
            return path;
        }

        private static void DrawShelves(Graphics g, Rectangle bounds)
        {
            using Pen shelfLine = new Pen(Color.FromArgb(13, 120, 185, 255), 1f);
            using Pen postLine = new Pen(Color.FromArgb(22, 130, 195, 255), 3f);
            using SolidBrush box = new SolidBrush(Color.FromArgb(9, 160, 210, 255));

            for (float x = 0f; x < bounds.Width * 0.46f; x += bounds.Width * 0.045f)
            {
                g.DrawLine(shelfLine, x, 0f, x, bounds.Height);
            }

            for (float y = bounds.Height * 0.07f; y < bounds.Height; y += bounds.Height * 0.115f)
            {
                g.DrawLine(shelfLine, 0f, y, bounds.Width * 0.47f, y);
            }

            g.DrawLine(postLine, bounds.Width * 0.015f, 0f, bounds.Width * 0.015f, bounds.Height);
            g.DrawLine(postLine, bounds.Width * 0.175f, 0f, bounds.Width * 0.175f, bounds.Height);
            g.DrawLine(postLine, bounds.Width * 0.335f, 0f, bounds.Width * 0.335f, bounds.Height);

            for (int row = 0; row < 5; row++)
            {
                for (int column = 0; column < 3; column++)
                {
                    float x = bounds.Width * (0.035f + column * 0.105f);
                    float y = bounds.Height * (0.10f + row * 0.17f);
                    g.FillRectangle(box, x, y, bounds.Width * 0.085f, bounds.Height * 0.055f);
                }
            }
        }

        private static void DrawSoftWaves(Graphics g, Rectangle bounds)
        {
            float w = bounds.Width;
            float h = bounds.Height;

            using (GraphicsPath backWave = new GraphicsPath())
            {
                backWave.AddBezier(w, h * 0.56f, w * 0.72f, h * 0.66f, w * 0.86f, h, w * 0.56f, h);
                backWave.AddLine(w * 0.56f, h, w, h);
                backWave.CloseFigure();

                using LinearGradientBrush backFill = new LinearGradientBrush(
                    new RectangleF(w * 0.54f, h * 0.55f, w * 0.46f, h * 0.45f),
                    Color.FromArgb(58, 84, 190, 255),
                    Color.FromArgb(14, 200, 235, 255),
                    90f);
                g.FillPath(backFill, backWave);
            }

            using (GraphicsPath frontWave = new GraphicsPath())
            {
                frontWave.AddBezier(w, h * 0.74f, w * 0.90f, h * 0.82f, w * 0.93f, h, w * 0.75f, h);
                frontWave.AddLine(w * 0.75f, h, w, h);
                frontWave.CloseFigure();

                using SolidBrush frontFill = new SolidBrush(Color.FromArgb(40, 140, 210, 255));
                g.FillPath(frontFill, frontWave);
            }

            using (GraphicsPath topArc = new GraphicsPath())
            {
                topArc.AddBezier(w, h * 0.01f, w * 0.885f, h * 0.04f, w * 0.84f, h * 0.14f, w, h * 0.17f);
                topArc.CloseFigure();

                using SolidBrush topFill = new SolidBrush(Color.FromArgb(20, 80, 170, 255));
                g.FillPath(topFill, topArc);
            }
        }
    }

    /// <summary>
    /// The "SALES" + "CORE" wordmark, drawn with the silver and cyan gradients
    /// used in the brand artwork.
    /// </summary>
    internal sealed class BrandTitle : Control
    {
        public BrandTitle()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            Font = new Font("Arial Black", 30F, FontStyle.Regular, GraphicsUnit.Point);
            Size = new Size(520, 70);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            const string first = "SALES";
            const string second = "CORE";

            StringFormat format = StringFormat.GenericTypographic;
            SizeF firstSize = g.MeasureString(first, Font, int.MaxValue, format);
            SizeF secondSize = g.MeasureString(second, Font, int.MaxValue, format);

            float x = (Width - (firstSize.Width + secondSize.Width)) / 2f;
            float y = (Height - firstSize.Height) / 2f + 2f;

            using SolidBrush shadow = new SolidBrush(Color.FromArgb(105, 2, 10, 34));
            g.DrawString(first, Font, shadow, x + 2f, y + 4f, format);
            g.DrawString(second, Font, shadow, x + firstSize.Width + 2f, y + 4f, format);

            using (LinearGradientBrush silver = new LinearGradientBrush(
                new RectangleF(x, y, firstSize.Width, firstSize.Height + 6f),
                Color.White,
                Color.FromArgb(162, 186, 214),
                90f))
            {
                g.DrawString(first, Font, silver, x, y, format);
            }

            using (LinearGradientBrush cyan = new LinearGradientBrush(
                new RectangleF(x + firstSize.Width, y, secondSize.Width, secondSize.Height + 6f),
                Color.FromArgb(92, 220, 255),
                Color.FromArgb(0, 132, 233),
                90f))
            {
                g.DrawString(second, Font, cyan, x + firstSize.Width, y, format);
            }
        }
    }

    /// <summary>
    /// The tagline under the wordmark, with the thin rules on either side.
    /// </summary>
    internal sealed class BrandSubtitle : Control
    {
        public BrandSubtitle()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 12.5F, FontStyle.Italic, GraphicsUnit.Point);
            Size = new Size(520, 66);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            const string lineOne = "A sale and inventory";
            const string lineTwo = "management system";

            using SolidBrush white = new SolidBrush(Color.FromArgb(243, 249, 255));
            using Pen rule = new Pen(Color.FromArgb(215, 236, 246, 255), 1.4f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            SizeF one = g.MeasureString(lineOne, Font);
            float xOne = (Width - one.Width) / 2f;
            float yOne = 2f;
            float lineHeight = Font.GetHeight(g);

            g.DrawString(lineOne, Font, white, xOne, yOne);
            g.DrawString(lineTwo, Font, white, (Width - g.MeasureString(lineTwo, Font).Width) / 2f, yOne + lineHeight + 2f);

            float ruleY = yOne + one.Height / 2f;
            g.DrawLine(rule, 28f, ruleY, xOne - 16f, ruleY);
            g.DrawLine(rule, xOne + one.Width + 16f, ruleY, Width - 28f, ruleY);
        }
    }

    /// <summary>
    /// The large "Login" heading with the gradient underline.
    /// </summary>
    internal sealed class LoginHeading : Control
    {
        public LoginHeading()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 38F, FontStyle.Bold, GraphicsUnit.Point);
            Size = new Size(460, 92);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            const string text = "Login";
            SizeF size = g.MeasureString(text, Font);
            float x = (Width - size.Width) / 2f;
            float y = -4f;

            using SolidBrush ink = new SolidBrush(LoginStyle.Heading);
            g.DrawString(text, Font, ink, x, y);

            float underlineWidth = size.Width * 0.78f;
            float underlineX = (Width - underlineWidth) / 2f;
            float underlineY = y + size.Height + 4f;

            using LinearGradientBrush underline = new LinearGradientBrush(
                new RectangleF(underlineX, underlineY, underlineWidth, 5f),
                Color.FromArgb(9, 78, 163),
                Color.FromArgb(30, 184, 255),
                0f);
            g.FillRectangle(underline, underlineX, underlineY, underlineWidth, 4f);
        }
    }

    /// <summary>
    /// A white, rounded input container with a soft border and shadow.
    /// </summary>
    internal sealed class LoginInputPanel : Panel
    {
        public LoginInputPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF shadowRect = new RectangleF(2f, 3f, Width - 4f, Height - 4f);
            using (GraphicsPath shadowPath = LoginStyle.RoundedRectangle(shadowRect, 13f))
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(18, 33, 92, 170)))
            {
                g.FillPath(shadow, shadowPath);
            }

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 3f);
            using (GraphicsPath path = LoginStyle.RoundedRectangle(rect, 13f))
            using (LinearGradientBrush fill = new LinearGradientBrush(rect, Color.White, Color.FromArgb(250, 253, 255), 90f))
            using (Pen border = new Pen(LoginStyle.Border, 1.3f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
        }
    }

    /// <summary>
    /// A rounded checkbox that matches the mockup instead of the default WinForms box.
    /// </summary>
    internal sealed class RoundedCheckBox : CheckBox
    {
        public RoundedCheckBox()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            AutoSize = false;
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            ForeColor = LoginStyle.Ink;
            Cursor = Cursors.Hand;
            Size = new Size(210, 30);
            SetStyle(ControlStyles.Opaque, false);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF box = new RectangleF(1f, (Height - 22f) / 2f, 22f, 22f);
            using (GraphicsPath path = LoginStyle.RoundedRectangle(box, 5f))
            using (SolidBrush fill = new SolidBrush(Color.White))
            {
                g.FillPath(fill, path);
                using Pen border = new Pen(Checked ? LoginStyle.Accent : Color.FromArgb(183, 200, 222), 1.6f);
                g.DrawPath(border, path);
            }

            if (Checked)
            {
                using Pen tick = new Pen(Color.FromArgb(9, 108, 222), 2.3f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                g.DrawLines(tick, new[]
                {
                    new PointF(box.Left + 5f, box.Top + 11f),
                    new PointF(box.Left + 9f, box.Top + 16f),
                    new PointF(box.Left + 17f, box.Top + 6f)
                });
            }

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                new Rectangle((int)box.Right + 9, 0, Width - (int)box.Right - 9, Height),
                ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
        }
    }

    /// <summary>
    /// The wide gradient login button with the door / arrow glyph.
    /// </summary>
    internal sealed class GradientButton : Button
    {
        private bool _hovered;
        private bool _pressed;

        public GradientButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold, GraphicsUnit.Point);
            Cursor = Cursors.Hand;
            Size = new Size(460, 72);
            SetStyle(ControlStyles.Opaque, false);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            _pressed = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            RectangleF rect = new RectangleF(0f, 0f, Width - 1f, Height - 1f);
            using GraphicsPath path = LoginStyle.RoundedRectangle(rect, 12f);

            Color start = Enabled
                ? (_pressed ? Color.FromArgb(7, 35, 95) : _hovered ? Color.FromArgb(12, 62, 150) : Color.FromArgb(9, 44, 115))
                : Color.FromArgb(125, 136, 155);
            Color end = Enabled
                ? (_pressed ? Color.FromArgb(12, 150, 226) : _hovered ? Color.FromArgb(24, 191, 255) : Color.FromArgb(11, 157, 235))
                : Color.FromArgb(155, 165, 180);

            using (LinearGradientBrush fill = new LinearGradientBrush(rect, start, end, 0f))
            {
                g.FillPath(fill, path);
            }

            using (LinearGradientBrush sheen = new LinearGradientBrush(
                new RectangleF(0f, 0f, Width, Height * 0.5f),
                Color.FromArgb(42, 255, 255, 255),
                Color.FromArgb(0, 255, 255, 255),
                90f))
            {
                GraphicsState state = g.Save();
                g.SetClip(path);
                g.FillRectangle(sheen, 0f, 0f, Width, Height * 0.5f);
                g.Restore(state);
            }

            Size textSize = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding);
            const float iconWidth = 28f;
            const float gap = 16f;
            float totalWidth = iconWidth + gap + textSize.Width;
            float startX = (Width - totalWidth) / 2f;

            DrawDoorIcon(g, startX, (Height - 26f) / 2f);

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                new Rectangle(
                    (int)(startX + iconWidth + gap),
                    0,
                    (int)Math.Ceiling((float)textSize.Width) + 2,
                    Height),
                ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
        }

        private static void DrawDoorIcon(Graphics g, float x, float y)
        {
            using Pen pen = new Pen(Color.White, 2.4f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            using (GraphicsPath door = new GraphicsPath())
            {
                door.AddLine(x + 18f, y + 1f, x + 2f, y + 1f);
                door.AddLine(x + 2f, y + 1f, x + 2f, y + 25f);
                door.AddLine(x + 2f, y + 25f, x + 18f, y + 25f);
                g.DrawPath(pen, door);
            }

            g.DrawLine(pen, x + 7f, y + 13f, x + 26f, y + 13f);
            g.DrawLine(pen, x + 20f, y + 7f, x + 26f, y + 13f);
            g.DrawLine(pen, x + 20f, y + 19f, x + 26f, y + 13f);
        }
    }
}
