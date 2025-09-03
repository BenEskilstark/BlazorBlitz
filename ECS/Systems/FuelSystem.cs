namespace BlazorBlitz.ECS.Systems;

using BlazorBlitz.ECS.Entities;
using BlazorBlitz.DataStructures;

public interface IFueled
{
    public int Fuel { get; set; }
    public int FuelConsumption { get; set; }
}

public class FuelSystem() : System()
{
    public override void Update(EntityContext entContext)
    {
        entContext.OfType<IFueled>().ForEach(entity =>
        {
            entity.Fuel -= entity.FuelConsumption;
        });
    }
}