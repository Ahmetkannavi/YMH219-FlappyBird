using FlappyBird;

var flight = new Flight();
flight.Restart();
Check(flight.State == FlightState.Ready && flight.Score == 0, "Başlangıç");
flight.Flap();
float start = flight.Y;
flight.Step(1f / 120);
Check(flight.Y < start, "Kanat çırpma");
for (int i = 0; i < 300; i++) flight.Step(1f / 120);
Check(flight.State == FlightState.Over && flight.Y + Flight.Radius >= Flight.Ground, "Zemin çarpışması");
flight.Restart();
flight.Flap();
flight.Gates[0].X = Flight.BirdX;
flight.Gates[0].Center = 60;
flight.Step(1f / 120);
Check(flight.State == FlightState.Over && flight.Score == 0, "Engel çarpışması");
flight.Restart();
flight.Flap();
for (int i = 0; i < 900 && flight.State == FlightState.Flying; i++)
{
    foreach (var gate in flight.Gates) gate.Center = 230;
    if (flight.Y > 245) flight.Flap();
    flight.Step(1f / 120);
}
Check(flight.Score >= 3 && flight.State == FlightState.Flying, "Geçitler, puanlama ve geri dönüşüm");
var first = flight.Gates[0];
first.X = -Flight.GateWidth - 1;
flight.Step(1f / 120);
Check(first.X >= Flight.Width && !first.Passed, "Engelin ekran dışında yenilenmesi");
flight.Restart();
Check(flight.Score == 0 && flight.State == FlightState.Ready && flight.Y == 222, "Yeniden başlatma");

static void Check(bool ok, string name)
{
    if (!ok) throw new Exception(name);
    Console.WriteLine("Geçti • " + name);
}
