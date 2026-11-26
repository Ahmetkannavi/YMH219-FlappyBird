namespace FlappyBird;

internal enum FlightState { Ready, Flying, Over }

internal sealed class Gate(float x, float center)
{
    public float X { get; set; } = x;
    public float Center { get; set; } = center;
    public bool Passed { get; set; }
}

internal sealed class Flight
{
    public const float BirdX = 206, Radius = 13, Ground = 455, Width = 860, Height = 480;
    public const float GateWidth = 58, HalfGap = 84;
    private readonly Random random = new();
    private float velocity;
    public float Y { get; private set; } = 222;
    public float Travel { get; private set; }
    public float Speed => 175 + Math.Min(Score, 15) * 3;
    public int Score { get; private set; }
    public FlightState State { get; private set; }
    public List<Gate> Gates { get; } = [];

    public void Restart()
    {
        Y = 222;
        velocity = 0;
        Score = 0;
        Travel = 0;
        Gates.Clear();
        Gates.Add(new Gate(544, 222));
        Gates.Add(new Gate(834, 246));
        Gates.Add(new Gate(1124, 194));
        Gates.Add(new Gate(1414, 236));
        State = FlightState.Ready;
    }

    public void Flap()
    {
        if (State == FlightState.Over) return;
        State = FlightState.Flying;
        velocity = -248;
    }

    public void Step(float seconds)
    {
        if (State != FlightState.Flying) return;
        velocity += 665 * seconds;
        Y += velocity * seconds;
        float distance = Speed * seconds;
        Travel += distance;
        if (Y + Radius >= Ground || Y - Radius <= 0) State = FlightState.Over;
        foreach (Gate gate in Gates)
        {
            gate.X -= distance;
            bool overlaps = BirdX + Radius > gate.X && BirdX - Radius < gate.X + GateWidth;
            if (overlaps && (Y - Radius < gate.Center - HalfGap || Y + Radius > gate.Center + HalfGap))
                State = FlightState.Over;
            if (!gate.Passed && gate.X + GateWidth < BirdX - Radius && State == FlightState.Flying)
            {
                gate.Passed = true;
                Score++;
            }
            if (gate.X + GateWidth < 0)
            {
                gate.X = Gates.Max(g => g.X) + 290;
                gate.Center = random.Next(155, 307);
                gate.Passed = false;
            }
        }
    }
}
