using _Project.Contracts.Database.Character;
using _Project.Contracts.Presentation.Character;
using _Project.Presentation.Character;
using UnityEngine;

namespace _Project.Infrastructure.Database.Character
{
    [CreateAssetMenu(fileName = "CharacterViewConfig", menuName = "ScriptableObjects/Configs/Character/CharacterViewConfig", order = 1)]
    public class CharacterViewConfig : ScriptableObject, ICharacterViewConfig
    {
        [SerializeField] private CharacterView _characterView;
        
        public ICharacterView CharacterView => _characterView;
    }
}