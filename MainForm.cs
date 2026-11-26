using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace FlappyBird;

internal sealed class MainForm : Form
{
    private readonly Flight flight = new();
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 15 };
    private readonly Stopwatch elapsed = new();
    private readonly HashSet<Keys> held = [];
    private int best;

    public MainForm()
    {
        Text = "Yelkanat • Flappy Bird";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(946, 528);
        MinimumSize = new Size(490, 330);
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.FromArgb(19, 44, 55);
        flight.Restart();
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (!held.Add(e.KeyCode)) return;
            if (e.KeyCode == Keys.R) flight.Restart();
            if (e.KeyCode is Keys.Space or Keys.Up) ActivateFlight();
            Invalidate();
        };
        KeyUp += (_, e) => held.Remove(e.KeyCode);
        Deactivate += (_, _) => { held.Clear(); clock.Stop(); };
        Activated += (_, _) => { elapsed.Restart(); clock.Start(); };
        MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) ActivateFlight(); };
        clock.Tick += (_, _) =>
        {
            float dt = Math.Min(0.05f, (float)elapsed.Elapsed.TotalSeconds);
            elapsed.Restart();
            while (dt > 0)
            {
                float part = Math.Min(dt, 1f / 120);
                flight.Step(part);
                dt -= part;
            }
            best = Math.Max(best, flight.Score);
            Invalidate();
        };
        FormClosed += (_, _) => clock.Dispose();
    }

    private void ActivateFlight()
    {
        if (flight.State == FlightState.Over) flight.Restart();
        flight.Flap();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float scale = Math.Min(ClientSize.Width / Flight.Width, ClientSize.Height / Flight.Height);
        g.TranslateTransform((ClientSize.Width - Flight.Width * scale) / 2, (ClientSize.Height - Flight.Height * scale) / 2);
        g.ScaleTransform(scale, scale);
        g.SetClip(new RectangleF(0, 0, Flight.Width, Flight.Height));
        Landscape.Draw(g, flight);
        using var cream = new SolidBrush(Color.FromArgb(255, 237, 200));
        using var deep = new SolidBrush(Color.FromArgb(242, 22, 49, 58));
        using var title = new Font("Georgia", 35, FontStyle.Bold, GraphicsUnit.Pixel);
        using var body = new Font("Segoe UI", 16, GraphicsUnit.Pixel);
        using var mono = new Font("Consolas", 15, FontStyle.Bold, GraphicsUnit.Pixel);
        g.FillRectangle(deep, 0, 0, 860, 43);
        g.DrawString("YELKANAT", mono, cream, 23, 12);
        g.DrawString($"GEÇİT   {flight.Score:00}      REKOR   {best:00}", mono, cream, 600, 12);
        if (flight.State == FlightState.Flying) return;
        bool over = flight.State == FlightState.Over;
        g.FillRectangle(deep, 48, 98, 416, 211);
        g.FillRectangle(Brushes.SandyBrown, 48, 98, 6, 211);
        g.DrawString(over ? "UÇUŞ SONUCU  /  GAME OVER" : "FLAPPY BIRD  /  KANYON ROTASI", mono, cream, 74, 124);
        g.DrawString(over ? "Uçuş bitti" : "Yelkanat", title, cream, 72, 156);
        g.DrawString(over ? $"Geçilen engel: {flight.Score}     Oturum rekoru: {best}" : "Taş geçitlerin arasından kanat çırp.", body, cream, 75, 209);
        if (!over)
        {
            var saved = g.Save();
            g.TranslateTransform(392, 180);
            g.ScaleTransform(1.65f, 1.65f);
            g.TranslateTransform(-Flight.BirdX, 0);
            Landscape.Bird(g, 0);
            g.Restore(saved);
        }
        g.FillRectangle(cream, 76, 253, 357, 35);
        g.DrawString(over ? "Boşluk veya tıkla  •  Yeniden başlat" : "Boşluk veya tıkla  •  Uçuşa başla", body, deep, 86, 259);
    }
}
