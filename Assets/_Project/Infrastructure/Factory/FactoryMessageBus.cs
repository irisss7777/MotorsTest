using System;
using System.Collections.Generic;
using _Project.Contracts.Signal.Character;
using MessagePipe;
using Zenject;

namespace _Project.Infrastructure.Factory
{
    public class FactoryMessageBus : IDisposable, IInitializable
    {
        [Inject] private readonly ISubscriber<CreateCharacterSignal> _createCharacterSub;
        
        private DisposableBagBuilder _disposable;
        
        public void Initialize()
        {
            _disposable = DisposableBag.CreateBuilder();
        }

        public void Subscribe(Action<CreateCharacterSignal> handler) => _createCharacterSub.Subscribe((message) => handler.Invoke(message)).AddTo(_disposable);

        public void Dispose()
        {
            _disposable.Build().Dispose();
        }
    }
}