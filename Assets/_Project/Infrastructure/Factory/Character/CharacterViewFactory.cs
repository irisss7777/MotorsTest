using _Project.Contracts.Database.Character;
using _Project.Contracts.Presentation.Character;
using _Project.Domain.Character;
using _Project.Presentation.Character;
using UnityEngine;
using Zenject;

namespace _Project.Infrastructure.Factory
{
    public class CharacterViewFactory
    {
        private ICharacterViewConfig _characterViewConfig;
        private CharacterServiceFactory _characterServiceFactory;

        [Inject]
        private void Construct(ICharacterViewConfig characterViewConfig, CharacterServiceFactory characterServiceFactory)
        {
            _characterViewConfig = characterViewConfig;
            _characterServiceFactory = characterServiceFactory;
        }

        public void CreateView(CharacterModel characterModel, ICharacterConfig characterConfig)
        {
            ICharacterView characterView = GameObject.Instantiate(_characterViewConfig.CharacterView as CharacterView, Vector2.zero, Quaternion.identity);
            
            _characterServiceFactory.CreateServices(characterView, characterModel, characterConfig);
        }
    }
}