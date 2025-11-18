namespace _Project.Contracts.Database.Physics
{
    public interface IPhysicsConfig
    {
        public float GravityScale { get; }
        public int GravityRayCount { get; }
    }
}