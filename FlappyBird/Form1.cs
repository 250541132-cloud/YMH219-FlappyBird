using System.Drawing.Drawing2D;

namespace FlappyBird;

public enum GameState { Ready, Playing, GameOver }

public class Bird
{
    public const int Width = 34, Height = 26;
    public const float Gravity = 0.5f, FlapPower = -8f;

    public float X { get; } = 90;
    public float Y { get; set; }
    public float Velocity { get; set; }

    public void Reset(float startY) { Y = startY; Velocity = 0; }
    public void Flap() => Velocity = FlapPower;
    public void Update() { Velocity += Gravity; Y += Velocity; }
    public RectangleF Bounds => new(X + 3, Y + 3, Width - 6, Height - 6);
}

public class Pipe
{
    public const int Width = 70, CapWidth = 80, CapHeight = 28;

    public float X { get; set; }
    public int GapY { get; set; }
    public int GapSize { get; set; }
    public bool Passed { get; set; }

    public RectangleF TopRect => new(X - 5, 0, CapWidth, GapY);
    public RectangleF BottomRect(int groundY) =>
        new(X - 5, GapY + GapSize, CapWidth, groundY - GapY - GapSize);
}

public class Cloud
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Scale { get; set; }
    public float Speed { get; set; }
}

public partial class Form1 : Form
{
    private const int W = 520, H = 640, GroundY = 560, PipeSpacing = 240;

    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 };
    private readonly Random _rnd = new();
    private readonly Bird _bird = new();
    private readonly List<Pipe> _pipes = new();
    private readonly List<Cloud> _clouds = new();
    private readonly string _bestFile = Path.Combine(AppContext.BaseDirectory, "highscore.txt");

    private GameState _state = GameState.Ready;
    private int _score, _level = 1, _best;
    private bool _newRecord;
    private float _groundOffset;
    private int _tick;

    private static readonly Font HudFont = new("Segoe UI", 20, FontStyle.Bold, GraphicsUnit.Pixel);
    private static readonly Font BigFont = new("Segoe UI", 46, FontStyle.Bold, GraphicsUnit.Pixel);
    private static readonly Font MidFont = new("Segoe UI", 24, FontStyle.Bold, GraphicsUnit.Pixel);
    private static readonly Font SmallFont = new("Segoe UI", 17, FontStyle.Bold, GraphicsUnit.Pixel);

    public Form1()
    {
        InitializeComponent();
        Text = "Flappy Bird";
        ClientSize = new Size(W, H);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;

        for (int i = 0; i < 5; i++)
            _clouds.Add(new Cloud
            {
                X = _rnd.Next(0, W),
                Y = _rnd.Next(60, 300),
                Scale = 0.8f + (float)_rnd.NextDouble() * 0.8f,
                Speed = 0.2f + (float)_rnd.NextDouble() * 0.3f
            });

        LoadBest();
        ResetGame();
        _timer.Tick += (_, _) => { UpdateGame(); Invalidate(); };
        _timer.Start();
    }

    private float PipeSpeed => Math.Min(3f + (_level - 1) * 0.5f, 7f);
    private int CurrentGap => 170 - Math.Min(_level - 1, 4) * 8;

    private void ResetGame()
    {
        _score = 0; _level = 1; _newRecord = false;
        _state = GameState.Ready;
        _bird.Reset(280);
        _pipes.Clear();
        for (int i = 0; i < 3; i++)
        {
            var p = new Pipe { X = W + 40 + i * PipeSpacing };
            RandomizeGap(p);
            _pipes.Add(p);
        }
    }

    private void RandomizeGap(Pipe p)
    {
        p.GapSize = CurrentGap;
        p.GapY = _rnd.Next(80, GroundY - p.GapSize - 80);
        p.Passed = false;
    }

    private void UpdateGame()
    {
        _tick++;
        foreach (var c in _clouds)
        {
            c.X -= c.Speed;
            if (c.X < -120) { c.X = W + 20; c.Y = _rnd.Next(60, 300); }
        }

        if (_state == GameState.Ready)
        {
            _bird.Y = 280 + (float)Math.Sin(_tick / 10.0) * 8;
            _groundOffset = (_groundOffset + 2) % 24;
            return;
        }
        if (_state == GameState.GameOver) return;

        _groundOffset = (_groundOffset + PipeSpeed) % 24;
        _bird.Update();
        if (_bird.Y < 0) { _bird.Y = 0; _bird.Velocity = 0; }

        foreach (var p in _pipes)
        {
            p.X -= PipeSpeed;

            if (!p.Passed && p.X + Pipe.Width < _bird.X)
            {
                p.Passed = true;
                _score++;
                _level = _score / 5 + 1;
            }
            if (p.X + Pipe.CapWidth < 0)
            {
                p.X = _pipes.Max(q => q.X) + PipeSpacing;
                RandomizeGap(p);
            }
        }

        var b = _bird.Bounds;
        bool hit = _bird.Y + Bird.Height >= GroundY;
        foreach (var p in _pipes)
            if (b.IntersectsWith(p.TopRect) || b.IntersectsWith(p.BottomRect(GroundY))) hit = true;

        if (hit) EndGame();
    }

    private void EndGame()
    {
        _state = GameState.GameOver;
        if (_score > _best)
        {
            _best = _score;
            _newRecord = true;
            SaveBest();
        }
    }

    private void LoadBest()
    {
        try
        {
            if (File.Exists(_bestFile) && int.TryParse(File.ReadAllText(_bestFile), out int v)) _best = v;
        }
        catch { _best = 0; }
    }

    private void SaveBest()
    {
        try { File.WriteAllText(_bestFile, _best.ToString()); }
        catch { }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.R) { ResetGame(); e.Handled = true; return; }
        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
        {
            Flap();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        base.OnKeyDown(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (_state == GameState.GameOver) ResetGame();
        else Flap();
        base.OnMouseDown(e);
    }

    private void Flap()
    {
        if (_state == GameState.Ready) _state = GameState.Playing;
        if (_state == GameState.Playing) _bird.Flap();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        DrawSky(g);
        foreach (var c in _clouds) DrawCloud(g, c);
        DrawBushes(g);
        foreach (var p in _pipes) DrawPipe(g, p);
        DrawGround(g);
        DrawBird(g);
        DrawHud(g);

        if (_state == GameState.Ready)
            DrawText(g, "Başlamak için SPACE veya tıkla", SmallFont, Brushes.White, new RectangleF(0, 200, W, 30));
        else if (_state == GameState.GameOver) DrawGameOver(g);
    }

    private void DrawSky(Graphics g)
    {
        using var br = new LinearGradientBrush(new Rectangle(0, 0, W, GroundY),
            Color.FromArgb(112, 196, 240), Color.FromArgb(205, 238, 250), 90f);
        g.FillRectangle(br, 0, 0, W, GroundY);
    }

    private static void DrawCloud(Graphics g, Cloud c)
    {
        float s = c.Scale, x = c.X, y = c.Y;
        g.FillEllipse(Brushes.White, x, y + 12 * s, 60 * s, 26 * s);
        g.FillEllipse(Brushes.White, x + 14 * s, y, 42 * s, 32 * s);
        g.FillEllipse(Brushes.White, x + 38 * s, y + 10 * s, 52 * s, 28 * s);
    }

    private static void DrawBushes(Graphics g)
    {
        using var br = new SolidBrush(Color.FromArgb(122, 202, 106));
        for (int x = -20; x < W + 40; x += 62)
            g.FillEllipse(br, x, GroundY - 34, 84, 64);
    }

    private static void DrawPipe(Graphics g, Pipe p)
    {
        int gapBottom = p.GapY + p.GapSize;
        FillPipePart(g, new RectangleF(p.X, 0, Pipe.Width, p.GapY - Pipe.CapHeight));
        FillPipePart(g, new RectangleF(p.X - 5, p.GapY - Pipe.CapHeight, Pipe.CapWidth, Pipe.CapHeight));
        FillPipePart(g, new RectangleF(p.X - 5, gapBottom, Pipe.CapWidth, Pipe.CapHeight));
        FillPipePart(g, new RectangleF(p.X, gapBottom + Pipe.CapHeight, Pipe.Width,
            GroundY - gapBottom - Pipe.CapHeight));
    }

    private static void FillPipePart(Graphics g, RectangleF r)
    {
        if (r.Height <= 0 || r.Width <= 0) return;
        using var br = new LinearGradientBrush(r, Color.Green, Color.Green, LinearGradientMode.Horizontal)
        {
            InterpolationColors = new ColorBlend
            {
                Colors = new[] { Color.FromArgb(84, 150, 40), Color.FromArgb(160, 226, 90), Color.FromArgb(84, 150, 40) },
                Positions = new[] { 0f, 0.4f, 1f }
            }
        };
        g.FillRectangle(br, r);
        using var pen = new Pen(Color.FromArgb(60, 100, 30), 2);
        g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
    }

    private void DrawGround(Graphics g)
    {
        using var sand = new SolidBrush(Color.FromArgb(222, 206, 142));
        using var grass = new SolidBrush(Color.FromArgb(120, 200, 70));
        using var stripe = new SolidBrush(Color.FromArgb(90, 160, 50));
        g.FillRectangle(sand, 0, GroundY + 15, W, H - GroundY - 15);
        g.FillRectangle(grass, 0, GroundY, W, 15);
        for (float x = -24 - _groundOffset; x < W + 24; x += 24)
        {
            g.FillPolygon(stripe, new[]
            {
                new PointF(x, GroundY), new PointF(x + 12, GroundY),
                new PointF(x + 4, GroundY + 15), new PointF(x - 8, GroundY + 15)
            });
        }
        using var line = new Pen(Color.FromArgb(70, 120, 40), 2);
        g.DrawLine(line, 0, GroundY, W, GroundY);
        using var line2 = new Pen(Color.FromArgb(190, 170, 110), 2);
        g.DrawLine(line2, 0, GroundY + 15, W, GroundY + 15);
    }

    private void DrawBird(Graphics g)
    {
        float angle = Math.Clamp(_bird.Velocity * 4f, -25f, 70f);
        if (_state == GameState.Ready) angle = 0;

        var state = g.Save();
        g.TranslateTransform(_bird.X + Bird.Width / 2f, _bird.Y + Bird.Height / 2f);
        g.RotateTransform(angle);

        using var body = new SolidBrush(Color.FromArgb(250, 200, 40));
        using var outline = new Pen(Color.FromArgb(200, 120, 20), 2);
        using var wing = new SolidBrush(Color.FromArgb(255, 232, 130));
        using var beak = new SolidBrush(Color.FromArgb(240, 100, 30));

        g.FillEllipse(body, -17, -13, 34, 26);
        g.DrawEllipse(outline, -17, -13, 34, 26);
        g.FillEllipse(wing, -13, 0, 16, 11);
        g.DrawEllipse(outline, -13, 0, 16, 11);
        g.FillEllipse(Brushes.White, 3, -11, 13, 13);
        g.DrawEllipse(Pens.Black, 3, -11, 13, 13);
        g.FillEllipse(Brushes.Black, 9, -7, 5, 5);
        g.FillPolygon(beak, new[] { new PointF(14, 0), new PointF(25, 4), new PointF(14, 9) });

        g.Restore(state);
    }

    private void DrawHud(Graphics g)
    {
        using var panel = new SolidBrush(Color.FromArgb(160, 20, 55, 65));
        using var gold = new SolidBrush(Color.FromArgb(255, 205, 30));
        var left = new RectangleF(12, 12, 270, 44);
        var right = new RectangleF(W - 12 - 200, 12, 200, 44);
        g.FillRectangle(panel, left);
        g.FillRectangle(panel, right);
        DrawText(g, $"Skor: {_score}   Seviye: {_level}", HudFont, Brushes.White, left);
        DrawText(g, $"En Yüksek: {_best}", HudFont, gold, right);
    }

    private void DrawGameOver(Graphics g)
    {
        using var panel = new SolidBrush(Color.FromArgb(205, 20, 55, 65));
        using var gold = new SolidBrush(Color.FromArgb(255, 205, 30));
        using var red = new SolidBrush(Color.FromArgb(255, 60, 60));

        const int pw = 420;
        float px = (W - pw) / 2f;
        g.FillRectangle(panel, px, 170, pw, 290);

        DrawText(g, "GAME OVER", BigFont, red, new RectangleF(px, 185, pw, 70));
        DrawText(g, $"Skor: {_score}   Seviye: {_level}", MidFont, Brushes.White, new RectangleF(px, 270, pw, 36));
        DrawText(g, $"En Yüksek: {_best}", MidFont, gold, new RectangleF(px, 312, pw, 36));
        if (_newRecord)
            DrawText(g, "YENİ REKOR!", MidFont, gold, new RectangleF(px, 354, pw, 36));
        DrawText(g, "Yeniden Başlat (R) veya tıkla", SmallFont, Brushes.White, new RectangleF(px, 410, pw, 30));
    }

    private static void DrawText(Graphics g, string text, Font font, Brush brush, RectangleF r)
    {
        using var sf = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap
        };
        var shadow = new RectangleF(r.X + 2, r.Y + 2, r.Width, r.Height);
        g.DrawString(text, font, Brushes.Black, shadow, sf);
        g.DrawString(text, font, brush, r, sf);
    }
}