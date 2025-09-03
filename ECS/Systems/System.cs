namespace BlazorBlitz.ECS.Systems;

using BlazorBlitz.ECS.Entities;

public abstract class System
{
    public abstract void Update(EntityContext entities);
}