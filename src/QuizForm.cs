using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace Wenyan
{
    internal sealed partial class QuizForm : Form
    {

        private const int DesignWidth = 1440;
        private const int DesignHeight = 810;
        private static readonly Color Paper = ColorTranslator.FromHtml("#F5F1E7");
        private static readonly Color Ivory = ColorTranslator.FromHtml("#FFFCF4");
        private static readonly Color Ink = ColorTranslator.FromHtml("#213730");
        private static readonly Color Green = ColorTranslator.FromHtml("#24594A");
        private static readonly Color DarkGreen = ColorTranslator.FromHtml("#193D33");
        private static readonly Color Muted = ColorTranslator.FromHtml("#54635A");
        private static readonly Color Line = ColorTranslator.FromHtml("#D9D2C1");
        private static readonly Color Red = ColorTranslator.FromHtml("#994A37");
        private static readonly Color PaleRed = ColorTranslator.FromHtml("#F4E2D9");
        private static readonly Color PaleGreen = ColorTranslator.FromHtml("#E3EDE1");
        private static readonly Color Gold = ColorTranslator.FromHtml("#E9CB92");

        private readonly Panel stage = new Panel();
        private readonly List<Placement> placements = new List<Placement>();
        private readonly Dictionary<string, Font> fonts = new Dictionary<string, Font>();
        private readonly Chapter[] chapters = QuestionBank.Chapters;
        private readonly Random random = new Random();
        private readonly Timer pulse = new Timer { Interval = 220 };
        private readonly Timer danceTimer = new Timer { Interval = 25 };
        private readonly Stopwatch danceClock = new Stopwatch();
        private readonly Label[] streakLabels = new Label[2];
        private readonly int[] portraits = { 0, 1 };
        private readonly int[][][] completed;
        private readonly Image landscape;
        private readonly CharacterArt characters = new CharacterArt();
        private readonly GameAudio audio = new GameAudio();
        private TouchButton screenMode;
        private DuelRound round;
        private int chapterIndex;
        private int levelIndex;
        private int pulseTick;
        private bool fullScreen;
        private bool muted;
        private bool musicEnabled = true;
        private bool inRound;
        private bool musicUnavailable;
        private bool soundUnavailable;

        private Chapter CurrentChapter { get { return chapters[chapterIndex]; } }
        private Level CurrentLevel { get { return CurrentChapter.Levels[levelIndex]; } }

        public QuizForm()
        {
            Text = "文言闯关 · 双人课堂赛";
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Paper;
            MinimumSize = new Size(800, 540);
            ClientSize = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            stage.BackColor = Paper;
            Controls.Add(stage);
            Resize += delegate { Arrange(); };
            pulse.Tick += AnimateStreak;
            danceTimer.Tick += AnimateDance;
            completed = chapters.Select(chapter => new int[chapter.Levels.Length][]).ToArray();
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("landscape.png"))
            using (var artwork = Image.FromStream(stream))
                landscape = new Bitmap(artwork);
            ShowHome();
        }

        public void ToggleFullScreen()
        {
            fullScreen = !fullScreen;
            WindowState = FormWindowState.Normal;
            FormBorderStyle = fullScreen ? FormBorderStyle.None : FormBorderStyle.Sizable;
            WindowState = fullScreen ? FormWindowState.Maximized : FormWindowState.Normal;
            if (screenMode != null)
                screenMode.Text = fullScreen ? "退出全屏" : "全屏";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F11 || (keyData == Keys.Escape && fullScreen))
            {
                ToggleFullScreen();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void BeginPage()
        {
            pulse.Stop();
            danceTimer.Stop();
            danceClock.Reset();
            stage.SuspendLayout();
            while (stage.Controls.Count > 0)
                stage.Controls[stage.Controls.Count - 1].Dispose();
            placements.Clear();
        }

        private void EndPage()
        {
            Arrange();
            stage.ResumeLayout(false);
        }

        private void Add(Control control, int x, int y, int w, int h, int size, bool bold, bool serif)
        {
            var bounds = new Rectangle(x, y, w, h);
            var panel = placements.LastOrDefault(item => item.Control is Panel && item.Bounds.Contains(bounds));
            Control parent = panel == null ? stage : panel.Control;
            var origin = panel == null ? Point.Empty : panel.Bounds.Location;
            placements.Add(new Placement(control, bounds, origin, size, bold, serif));
            parent.Controls.Add(control);
        }

        private void Arrange()
        {
            float scale = Math.Min(ClientSize.Width / (float)DesignWidth, ClientSize.Height / (float)DesignHeight);
            if (scale <= 0)
                return;
            var size = new Size((int)(DesignWidth * scale), (int)(DesignHeight * scale));
            stage.Bounds = new Rectangle((ClientSize.Width - size.Width) / 2, (ClientSize.Height - size.Height) / 2, size.Width, size.Height);
            foreach (var item in placements)
            {
                Rectangle bounds = item.Bounds;
                item.Control.Bounds = new Rectangle(
                    (int)(bounds.X * scale) - (int)(item.Origin.X * scale),
                    (int)(bounds.Y * scale) - (int)(item.Origin.Y * scale),
                    (int)(bounds.Right * scale) - (int)(bounds.X * scale),
                    (int)(bounds.Bottom * scale) - (int)(bounds.Y * scale));
                if (item.Size == 0)
                    continue;
                int pixels = Math.Max(9, (int)Math.Round(item.Size * scale));
                string key = pixels + "/" + item.Bold + "/" + item.Serif;
                Font font;
                if (!fonts.TryGetValue(key, out font))
                {
                    font = new Font(item.Serif ? "SimSun" : "Microsoft YaHei", pixels,
                        item.Bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
                    fonts[key] = font;
                }
                item.Control.Font = font;
            }
        }

        private void Block(int x, int y, int w, int h, Color color)
        {
            Add(new Panel { BackColor = color, TabStop = false }, x, y, w, h, 0, false, false);
        }

        private Label LabelAt(string text, int x, int y, int w, int h, int size, Color color, Color background,
            bool bold = false, bool serif = false, ContentAlignment align = ContentAlignment.MiddleLeft)
        {
            var label = new Label { Text = text, ForeColor = color, BackColor = background, TextAlign = align, UseMnemonic = false };
            Add(label, x, y, w, h, size, bold, serif);
            return label;
        }

        private TouchButton ButtonAt(string text, string name, int x, int y, int w, int h, int size,
            Action action, bool primary = false)
        {
            var button = new TouchButton { Text = text, Name = name };
            button.PaintWith(primary ? Green : Ivory, primary ? Color.White : Ink, primary ? Green : Line);
            button.Click += delegate { action(); };
            Add(button, x, y, w, h, size, true, false);
            return button;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                pulse.Dispose();
                danceTimer.Dispose();
                audio.Dispose();
                characters.Dispose();
                if (landscape != null)
                    landscape.Dispose();
                foreach (var font in fonts.Values)
                    font.Dispose();
            }
        }

        private sealed class Placement
        {
            public readonly Control Control;
            public readonly Rectangle Bounds;
            public readonly Point Origin;
            public readonly int Size;
            public readonly bool Bold;
            public readonly bool Serif;

            public Placement(Control control, Rectangle bounds, Point origin, int size, bool bold, bool serif)
            {
                Control = control;
                Bounds = bounds;
                Origin = origin;
                Size = size;
                Bold = bold;
                Serif = serif;
            }
        }
    }
}

