using System;
using System.Collections.Generic;
using _Project.Application.Services;
using _Project.Application.Services.Core;
using _Project.Application.Services.MessageBus;
using _Project.Contracts.Database.Character;
using _Project.Contracts.Database.Physics;
using _Project.Contracts.DTO.Character;
using _Project.Contracts.Presentation.Character;
using _Project.Domain.Character;
using MessagePipe;
using UnityEngine.InputSystem;
using Zenject;

namespace _Project.Infrastructure.Factory
{
    public class CharacterServiceFactory : IDisposable
    {
        private CustomUpdate _customUpdate;
        private IPhysicsConfig _physicsConfig;
        private MoveInputMessageBus _moveInputMessageBus;
        
        [Inject] private readonly ISubscriber<CharacterWalkDTO> _characterWalk;
        [Inject] private readonly ISubscriber<CharacterJumpSignal> _characterJump;
        
        private readonly List<IDisposable> _servicesBag = new();

        [Inject]
        private void Construct(CustomUpdate customUpdate, IPhysicsConfig physicsConfig, MoveInputMessageBus moveInputMessageBus)
        {
            _customUpdate = customUpdate;
            _physicsConfig = physicsConfig;
            _moveInputMessageBus = moveInputMessageBus;
        }

        public void CreateServices(ICharacterView characterView, CharacterModel characterModel, ICharacterConfig characterViewConfig)
        {
            var finalizeForce = new FinalizeForceService(_customUpdate, characterView);
            
            var moveInput = new MoveInputService(characterModel, characterViewConfig.JumpTime, _moveInputMessageBus);
            
            _servicesBag.Add(finalizeForce);
            _servicesBag.Add(moveInput);
            _servicesBag.Add(new NormalizeGravityService(_customUpdate, characterView, finalizeForce, _physicsConfig));
            _servicesBag.Add(new MoveService(moveInput, finalizeForce));
        }

        public void Dispose()
        {
            foreach (var disposable in _servicesBag)
            {
                disposable.Dispose();
            }
        }
    }
}