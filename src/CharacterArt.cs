using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace Wenyan
{
    internal sealed class CharacterArt : IDisposable
    {
        // Each rectangle contains one transparent sprite in the atlas, indexed by pose, then character.
        private static readonly Rectangle[,] Frames =
        {
            { Frame(52, 13, 247, 420), Frame(328, 12, 538, 420), Frame(655, 4, 828, 419), Frame(924, 27, 1118, 420) },
            { Frame(24, 444, 293, 849), Frame(311, 449, 580, 848), Frame(612, 439, 869, 848), Frame(905, 458, 1172, 849) },
            { Frame(47, 880, 304, 1295), Frame(325, 890, 590, 1294), Frame(627, 877, 888, 1294), Frame(913, 894, 1176, 1294) }
        };
        private readonly Bitmap atlas;

        public CharacterArt()
        {
            using (var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("characters.png"))
            using (var image = Image.FromStream(resource))
                atlas = new Bitmap(image);
        }

        private static Rectangle Frame(int left, int top, int right, int bottom)
        {
            return Rectangle.FromLTRB(left, top, right, bottom);
        }

        public void Paint(Graphics graphics, int character, int pose, RectangleF area, bool portrait = false)
        {
            Rectangle source = Frames[pose, character];
            if (portrait)
                source.Height = (int)(source.Height * 0.54f);
            float scale = Math.Min(area.Width / source.Width, area.Height / source.Height);
            float width = source.Width * scale;
            float height = source.Height * scale;
            var destination = Rectangle.Round(new RectangleF(area.X + (area.Width - width) / 2,
                area.Y + area.Height - height, width, height));
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.DrawImage(atlas, destination, source, GraphicsUnit.Pixel);
        }

        public void Dispose()
        {
            atlas.Dispose();
        }
    }

    internal sealed class CharacterPortrait : Control
    {
        private readonly CharacterArt art;
        private readonly int character;
        private readonly Color backing;

        public CharacterPortrait(CharacterArt art, int character, Color backing)
        {
            this.art = art;
            this.character = character;
            this.backing = backing;
            DoubleBuffered = true;
            ResizeRedraw = true;
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            float width = Math.Min(Width, Height) - 2;
            if (width <= 0)
                return;
            var circle = new RectangleF((Width - width) / 2, (Height - width) / 2, width, width);
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(backing))
                graphics.FillEllipse(brush, circle);
            using (var mask = new GraphicsPath())
            {
                mask.AddEllipse(circle);
                graphics.SetClip(mask, CombineMode.Intersect);
                art.Paint(graphics, character, 0, RectangleF.Inflate(circle, -width * 0.06f, 0), true);
            }
        }
    }

    internal sealed class CharacterDance : Control
    {
        public const int DurationMilliseconds = 2000;
        private readonly CharacterArt art;
        private readonly int character;
        private int elapsed;

        public CharacterDance(CharacterArt art, int character, Color background)
        {
            this.art = art;
            this.character = character;
            BackColor = background;
            DoubleBuffered = true;
            ResizeRedraw = true;
            TabStop = false;
        }

        public void Seek(int milliseconds)
        {
            elapsed = milliseconds;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float beat = elapsed / 180f;
            int pose = (int)beat % 2 + 1;
            float bounce = (float)Math.Sin(Math.PI * (beat % 1));
            float shift = (pose == 1 ? -1 : 1) * Width * 0.05f;
            float jump = bounce * Height * 0.10f;
            using (var shadow = new SolidBrush(Color.FromArgb(35, Color.SaddleBrown)))
                graphics.FillEllipse(shadow, Width * 0.32f, Height * 0.88f, Width * 0.36f, Height * 0.07f);
            using (var spark = new SolidBrush(Color.FromArgb(235, 175, 58)))
            {
                Spark(graphics, spark, Width * 0.18f, Height * (0.3f - bounce * 0.06f), Width * 0.042f);
                Spark(graphics, spark, Width * 0.83f, Height * (0.4f + bounce * 0.08f), Width * 0.052f);
                Spark(graphics, spark, Width * 0.72f, Height * 0.17f, Width * 0.027f);
            }
            art.Paint(graphics, character, pose, new RectangleF(Width * 0.14f + shift, Height * 0.13f - jump,
                Width * 0.72f, Height * 0.77f));
        }

        private static void Spark(Graphics graphics, Brush brush, float x, float y, float radius)
        {
            graphics.FillPolygon(brush, new[]
            {
                new PointF(x, y - radius), new PointF(x + radius * 0.25f, y - radius * 0.22f),
                new PointF(x + radius, y), new PointF(x + radius * 0.25f, y + radius * 0.22f),
                new PointF(x, y + radius), new PointF(x - radius * 0.25f, y + radius * 0.22f),
                new PointF(x - radius, y), new PointF(x - radius * 0.25f, y - radius * 0.22f)
            });
        }
    }
}
