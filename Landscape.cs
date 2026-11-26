using System.Drawing.Drawing2D;

namespace FlappyBird;

internal static class Landscape
{
    private static void Polygon(Graphics g, string color, params PointF[] points)
    {
        using var fill = new SolidBrush(ColorTranslator.FromHtml(color));
        g.FillPolygon(fill, points);
    }

    public static void Draw(Graphics g, Flight flight)
    {
        using var sky = new LinearGradientBrush(new Rectangle(0, 0, 860, 480),
            Color.FromArgb(117, 184, 186), Color.FromArgb(255, 215, 156), 90f);
        g.FillRectangle(sky, 0, 0, 860, 480);
        using var sun = new SolidBrush(Color.FromArgb(255, 225, 172));
        g.FillEllipse(sun, 582, 69, 116, 116);
        using var haze = new Pen(Color.FromArgb(140, 248, 239, 208), 2);
        for (int i = 0; i < 10; i++)
        {
            float x = (i * 111 + 1000 - flight.Travel * .09f % 1000) % 1000 - 60;
            float y = 65 + i * 37 % 120;
            g.DrawLine(haze, x, y, x + 35 + i * 2, y);
        }
        Ridge(g, flight.Travel * .10f, 310, 62, "#91a69b");
        Ridge(g, flight.Travel * .20f, 357, 88, "#728f87");
        Ridge(g, flight.Travel * .30f, 418, 68, "#4f7674");
        foreach (Gate gate in flight.Gates)
        {
            Rock(g, gate.X, 0, gate.Center - Flight.HalfGap, true);
            Rock(g, gate.X, gate.Center + Flight.HalfGap, Flight.Ground, false);
        }
        Bird(g, flight.Y);
        using var earth = new SolidBrush(Color.FromArgb(29, 64, 68));
        g.FillRectangle(earth, 0, Flight.Ground, 860, 25);
        using var sand = new Pen(Color.FromArgb(255, 198, 130), 3);
        g.DrawLine(sand, 0, Flight.Ground, 860, Flight.Ground);
    }

    private static void Ridge(Graphics g, float shift, int y, int amplitude, string color)
    {
        List<PointF> points = [new(-200, 480)];
        for (int i = -1; i < 16; i++)
        {
            int phase = (i + 12) % 6;
            float h = phase switch { 0 => .1f, 1 => .62f, 2 => 1, 3 => .53f, 4 => .75f, _ => .30f };
            points.Add(new(i * 83 - shift % 498, y - h * amplitude));
        }
        points.Add(new(1100, 480));
        Polygon(g, color, points.ToArray());
    }

    private static void Rock(Graphics g, float x, float top, float bottom, bool ceiling)
    {
        float edge = ceiling ? bottom : top;
        float tip = ceiling ? -10 : 10;
        Polygon(g, "#925b47", new(x, top), new(x+58, top), new(x+58,bottom), new(x,bottom));
        Polygon(g, "#cb8862", new(x,top), new(x+29,top), new(x+18,bottom), new(x,bottom));
        Polygon(g, "#efb782", new(x,edge), new(x+58,edge), new(x+54,edge+tip), new(x+5,edge+tip));
    }

    private static void Bird(Graphics g, float y)
    {
        var saved = g.Save();
        g.TranslateTransform(Flight.BirdX, y);
        Polygon(g,"#185765",new(-24,6),new(-4,-7),new(10,-13),new(19,-7),new(10,2),new(-3,13));
        Polygon(g,"#ffc375",new(-19,7),new(9,-2),new(18,-7),new(9,5),new(-2,13));
        Polygon(g,"#f7e4bc",new(-22,-24),new(4,-4),new(-8,5));
        Polygon(g,"#529ba4",new(-22,-24),new(-6,-5),new(-8,5));
        Polygon(g,"#253d45",new(17,-9),new(34,-10),new(18,-5));
        g.FillEllipse(Brushes.White,10,-10,3,3);
        g.Restore(saved);
    }
}
