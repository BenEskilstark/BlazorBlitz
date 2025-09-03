namespace BlazorBlitz.ECS.Systems;

using BlazorBlitz.ECS.Entities;
using BlazorBlitz.DataStructures;

public interface IShoots
{
    public int Ammo { get; set; }
    public Func<Entity> MakeProjectile { get; set; }
}

public class ShootingSystem() : System()
{
    public override void Update(EntityContext entContext)
    {
        entContext.OfType<IShoots>().ForEach(entity =>
        {
            if (entity.Ammo > 0)
            {
                entity.Ammo -= 1;
                Entity projectile = entity.MakeProjectile();
                entContext.Add(projectile);
            }
        });
    }
}