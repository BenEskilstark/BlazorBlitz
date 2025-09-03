namespace BlazorBlitz.ECS.Entities;

using Coord = (int X, int Y);
using Radians = double;

public abstract class Entity()
{
    public int EntityID { get; set; }
    public virtual string Name { get; set; } = "";
    public Coord Position { get; set; }
    public string Color { get; set; } = "orange";
    public int? PlayerID { get; set; }

    public Radians Direction { get; set; }
    public double Speed { get; set; }


    public override string ToString()
    {
        string res = $"#{EntityID}, Name: {Name}, At: {Position}, ";
        if (Color != null) res += $"Color: {Color}\n";
        if (PlayerID != null) res += $"PlayerID: {PlayerID}";

        return res;
    }
}