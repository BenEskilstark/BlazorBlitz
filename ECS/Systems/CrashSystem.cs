namespace BlazorBlitz.ECS.Systems;

using BlazorBlitz.ECS.Entities;
using BlazorBlitz.DataStructures;

public interface ICrashes
{
    public double Altitude { get; set; }
    public double ClimbSpeed { get; set; }
    public bool IsDestroyed { get; set; }
}

public class CrashSystem() : System()
{
    public override void Update(EntityContext entContext)
    {
        entContext.OfType<ICrashes>().ForEach(entity =>
        {
            if (entity.Altitude <= 0 && entity.ClimbSpeed < 0)
            {
                entity.IsDestroyed = true;
            }
        });
    }
}