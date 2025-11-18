using System;
using _Project.Contracts.Database.Character;
using _Project.Contracts.Signal.Character;
using _Project.Domain.Character;
using MessagePipe;
using Zenject;

namespace _Project.Infrastructure.Factory
{
    public class CharacterModelFactory : IInitializable, IDisposable
    {
        private ICharacterConfig _characterConfig;
        private CharacterViewFactory _characterViewFactory;

        private FactoryMessageBus _factoryMessageBus;
        

        [Inject]
        private void Construct(ICharacterConfig characterConfig, CharacterViewFactory characterViewFactory, FactoryMessageBus factoryMessageBus)
        {
            _characterConfig = characterConfig;
            _characterViewFactory = characterViewFactory;

            _factoryMessageBus = factoryMessageBus;
        }

        public void Initialize()
        {
            _factoryMessageBus.Subscribe(CreateCharacter);
        }

        public void CreateCharacter(CreateCharacterSignal signal)
        {
            var character = new CharacterModel(_characterConfig.MoveSpeed, _characterConfig.JumpForce);
            
            _characterViewFactory.CreateView(character, _characterConfig);
        }

        public void Dispose()
        {
            _factoryMessageBus.Dispose();
        }
    }
}