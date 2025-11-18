namespace _Project.Contracts.Database.Character
{
    public interface ICharacterConfig
    {
        public float MoveSpeed { get; }
        public float JumpForce { get; }        
        public float JumpTime { get; }
    }
}