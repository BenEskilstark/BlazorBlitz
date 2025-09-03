namespace BlazorBlitz.ECS.Systems;

using BlazorBlitz.ECS.Entities;
using BlazorBlitz.DataStructures;

using Coord = (int X, int Y);
using Radians = double;

public interface IFlyer
{
    public Coord Position { get; set; }
    public Radians Direction { get; set; }
    public double Speed { get; set; }
    public double ThetaSpeed { get; set; }

    public double Altitude { get; set; }
    public double ClimbSpeed { get; set; }
}

public class FlightSystem() : System()
{
    public override void Update(EntityContext entContext)
    {
        entContext.OfType<IFlyer>().ForEach(flyer =>
        {
            var newX = flyer.Position.X + (int)(flyer.Speed * Math.Cos(flyer.Direction));
            var newY = flyer.Position.Y + (int)(flyer.Speed * Math.Sin(flyer.Direction));
            flyer.Position = (newX, newY);

            flyer.Direction += flyer.ThetaSpeed;
            flyer.Direction %= 2 * Math.PI;

            flyer.Altitude += flyer.ClimbSpeed;
        });
    }
}