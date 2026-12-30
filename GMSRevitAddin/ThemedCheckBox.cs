using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GMSRevitAddin
{
    /// <summary>
    /// A check box drawn in the add-in's gray scale instead of the Windows accent color. Sized from the
    /// font, so it follows display scaling. Behavior and accessibility are the standard CheckBox's.
    /// </summary>
    public class ThemedCheckBox : CheckBox
    {
        private const TextFormatFlags TextFlags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter
            | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;

        private int BoxSize { get { return (int)Math.Round(Font.Height * 0.72); } }
        private int Gap { get { return BoxSize / 2; } }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size text = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFlags);
            return new Size(BoxSize + Gap + text.Width + 4, Math.Max(text.Height, Font.Height) + 6);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent == null ? BackColor : Parent.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int size = BoxSize;
            var box = new RectangleF(0.5f, (Height - size) / 2 + 0.5f, size - 1, size - 1);
            using (GraphicsPath path = Rounded(box, size * 0.2f))
            {
                if (Checked)
                {
                    using (var fill = new SolidBrush(Enabled ? DarkTheme.CurrentPrimaryFill : DarkTheme.CurrentMutedText))
                        g.FillPath(fill, path);
                    using (var pen = new Pen(DarkTheme.CurrentPrimaryText, size / 9f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                        g.DrawLines(pen, new[]
                        {
                            new PointF(box.X + box.Width * 0.24f, box.Y + box.Height * 0.52f),
                            new PointF(box.X + box.Width * 0.43f, box.Y + box.Height * 0.71f),
                            new PointF(box.X + box.Width * 0.77f, box.Y + box.Height * 0.31f)
                        });
                }
                else
                {
                    using (var pen = new Pen(DarkTheme.CurrentMutedText, Math.Max(1f, size / 14f)))
                        g.DrawPath(pen, path);
                }
            }

            var text = new Rectangle(size + Gap, 0, Width - size - Gap, Height);
            TextRenderer.DrawText(g, Text, Font, text, Enabled ? ForeColor : DarkTheme.CurrentMutedText, TextFlags);
            if (Focused && ShowFocusCues)
                ControlPaint.DrawFocusRectangle(g, text, ForeColor, Parent == null ? BackColor : Parent.BackColor);
        }

        private static GraphicsPath Rounded(RectangleF r, float radius)
        {
            float d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
