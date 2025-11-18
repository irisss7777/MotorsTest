using _Project.Contracts.Presentation.Character;

namespace _Project.Contracts.Database.Character
{
    public interface ICharacterViewConfig
    {
        public ICharacterView CharacterView { get; }
    }
}