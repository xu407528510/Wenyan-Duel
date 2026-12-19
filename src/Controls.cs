using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Wenyan
{
    internal sealed class Artwork : Control
    {
        private readonly Image image;

        public Artwork(Image image)
        {
            this.image = image;
            TabStop = false;
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width == 0 || Height == 0)
                return;
            float scale = Math.Max(Width / (float)image.Width, Height / (float)image.Height);
            float width = image.Width * scale;
            float height = image.Height * scale;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(image, (Width - width) / 2, (Height - height) / 2, width, height);
        }
    }

    internal sealed class TouchButton : Button
    {
        private Color fill;
        private Color ink;
        private Color edge;
        private bool hovered;

        public bool IsChapter { get; set; }
        public bool KeepColorsWhenDisabled { get; set; }
        public CharacterArt CharacterArt { get; set; }
        public int CharacterIndex { get; set; }

        public TouchButton()
        {
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public void PaintWith(Color background, Color foreground, Color border)
        {
            fill = background;
            ink = foreground;
            edge = border;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hovered = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(Parent.BackColor);
            if (Width < 3 || Height < 3)
                return;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            bool inactive = !Enabled && !KeepColorsWhenDisabled;
            Color body = inactive ? ColorTranslator.FromHtml("#E8E2D6") : fill;
            Color letters = inactive ? ColorTranslator.FromHtml("#665E52") : ink;
            Color border = inactive ? body : edge;
            if (hovered && Enabled)
                body = ControlPaint.Light(body, 0.12f);
            using (GraphicsPath path = RoundedPath(Width, Height, Math.Min(15, Height / 4)))
            using (var brush = new SolidBrush(body))
            using (var pen = new Pen(border, Focused ? 2 : 1))
            {
                graphics.FillPath(brush, path);
                graphics.DrawPath(pen, path);
                if (Focused && ShowFocusCues)
                    ControlPaint.DrawFocusRectangle(graphics, Rectangle.Inflate(ClientRectangle, -5, -5), letters, body);
            }
            if (IsChapter)
                DrawChapter(graphics);
            else if (CharacterArt != null)
            {
                int artWidth = Width / 3;
                int padding = Height / 10;
                CharacterArt.Paint(graphics, CharacterIndex, 0, new RectangleF(padding, padding, artWidth, Height - 2 * padding));
                DrawLine(graphics, Text, Font, letters, artWidth + 2 * padding, 0, Width - artWidth - 3 * padding, Height);
            }
            else
                TextRenderer.DrawText(graphics, Text, Font, ClientRectangle, letters,
                    TextFormatFlags.NoPrefix | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void DrawChapter(Graphics graphics)
        {
            var lines = Text.Split('\n');
            float scale = Font.Size / 24;
            int inset = (int)(24 * scale);
            int width = Width - 2 * inset;
            using (var small = new Font("Microsoft YaHei", 17 * scale, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var title = new Font("SimSun", 39 * scale, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                DrawLine(graphics, lines[0], small, ColorTranslator.FromHtml("#994A37"), inset, Height * 14 / 100, width, Height * 20 / 100);
                DrawLine(graphics, lines[1], title, ink, inset, Height * 34 / 100, width, Height * 37 / 100);
                DrawLine(graphics, lines[2], small, ColorTranslator.FromHtml("#54635A"), inset, Height * 69 / 100, width, Height * 23 / 100);
                DrawLine(graphics, "→", small, ColorTranslator.FromHtml("#994A37"), Width - inset - (int)(24 * scale),
                    Height * 15 / 100, (int)(25 * scale), Height * 20 / 100);
            }
        }

        private static void DrawLine(Graphics graphics, string text, Font font, Color color, int x, int y, int width, int height)
        {
            TextRenderer.DrawText(graphics, text, font, new Rectangle(x, y, width, height), color,
                TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter);
        }

        private static GraphicsPath RoundedPath(int width, int height, int diameter)
        {
            var path = new GraphicsPath();
            int right = width - diameter - 2;
            int bottom = height - diameter - 2;
            path.AddArc(1, 1, diameter, diameter, 180, 90);
            path.AddArc(right, 1, diameter, diameter, 270, 90);
            path.AddArc(right, bottom, diameter, diameter, 0, 90);
            path.AddArc(1, bottom, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
